import { useEffect, useState } from 'react'
import { Table, Card, Typography, Select, Button, DatePicker, Space, message, Row, Col } from 'antd'
import { FileTextOutlined, DownloadOutlined } from '@ant-design/icons'
import { reportApi, associationApi } from '../../api/endpoints'

const { Title } = Typography
const { RangePicker } = DatePicker

export default function ReportsPage() {
  const [data, setData] = useState([])
  const [loading, setLoading] = useState(true)
  const [associations, setAssociations] = useState([])
  const [reportType, setReportType] = useState('DonationsSummary')
  const [associationId, setAssociationId] = useState(null)
  const [dateRange, setDateRange] = useState(null)
  const [generating, setGenerating] = useState(false)

  const fetchData = async () => {
    setLoading(true)
    try {
      const [repRes, assocRes] = await Promise.all([
        reportApi.getAll({ page: 1, pageSize: 50 }),
        associationApi.getAll({ page: 1, pageSize: 100 }),
      ])
      setData(repRes.data.items)
      setAssociations(assocRes.data.items)
    } catch { message.error('فشل تحميل التقارير') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [])

  const handleGenerate = async () => {
    setGenerating(true)
    try {
      const payload = { reportType, associationId: associationId || undefined }
      if (dateRange) {
        payload.startDate = dateRange[0].toISOString()
        payload.endDate = dateRange[1].toISOString()
      }
      await reportApi.generate(payload)
      message.success('تم إنشاء التقرير')
      fetchData()
    } catch { message.error('فشل إنشاء التقرير') }
    finally { setGenerating(false) }
  }

  const handleExport = async (id) => {
    try {
      const { data: result } = await reportApi.export(id, 'json')
      const blob = new Blob([JSON.stringify(result, null, 2)], { type: 'application/json' })
      const url = URL.createObjectURL(blob)
      const a = document.createElement('a')
      a.href = url; a.download = `report-${id}.json`; a.click()
      URL.revokeObjectURL(url)
    } catch { message.error('فشل التصدير') }
  }

  const columns = [
    { title: 'العنوان', dataIndex: 'title' },
    { title: 'النوع', dataIndex: 'reportType' },
    { title: 'تاريخ الإنشاء', dataIndex: 'generatedAt', render: (v) => new Date(v).toLocaleString('ar-SA') },
    { title: 'بواسطة', dataIndex: 'generatedByUserName' },
    {
      title: '', render: (_, r) => (
        <Button icon={<DownloadOutlined />} onClick={() => handleExport(r.id)}>تصدير</Button>
      ),
    },
  ]

  return (
    <div>
      <Title level={4}>التقارير</Title>
      <Card title="إنشاء تقرير جديد" style={{ marginBottom: 16 }}>
        <Row gutter={[16, 16]}>
          <Col xs={24} sm={12} md={6}>
            <Select
              style={{ width: '100%' }}
              value={reportType}
              onChange={setReportType}
              options={[
                { value: 'DonationsSummary', label: 'ملخص التبرعات' },
                { value: 'AssociationPerformance', label: 'أداء الجمعيات' },
                { value: 'DonorActivity', label: 'نشاط المتبرعين' },
              ]}
            />
          </Col>
          <Col xs={24} sm={12} md={6}>
            <Select
              style={{ width: '100%' }}
              placeholder="جميع الجمعيات"
              allowClear
              value={associationId}
              onChange={setAssociationId}
              options={associations.map(a => ({ value: a.id, label: a.name }))}
            />
          </Col>
          <Col xs={24} sm={12} md={6}>
            <RangePicker
              style={{ width: '100%' }}
              onChange={(dates) => setDateRange(dates)}
            />
          </Col>
          <Col xs={24} sm={12} md={6}>
            <Button type="primary" icon={<FileTextOutlined />} loading={generating} onClick={handleGenerate} block>
              إنشاء التقرير
            </Button>
          </Col>
        </Row>
      </Card>
      <Card title="التقارير السابقة">
        <Table dataSource={data} columns={columns} rowKey="id" loading={loading} />
      </Card>
    </div>
  )
}
