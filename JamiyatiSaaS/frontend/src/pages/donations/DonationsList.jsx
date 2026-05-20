import { useEffect, useState } from 'react'
import { Table, Button, Tag, Card, Typography, Space, Select, message } from 'antd'
import { EyeOutlined, PlusOutlined } from '@ant-design/icons'
import { useNavigate } from 'react-router-dom'
import { donationApi } from '../../api/endpoints'
import CreateDonationModal from '../../components/common/CreateDonationModal'

const { Title } = Typography

const statusColors = {
  Pending: 'orange', Collected: 'blue', Delivered: 'green', Cancelled: 'red',
}

export default function DonationsList() {
  const [data, setData] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [statusFilter, setStatusFilter] = useState(null)
  const navigate = useNavigate()

  const fetchData = async () => {
    setLoading(true)
    try {
      const params = { page: 1, pageSize: 100 }
      if (statusFilter) params.status = statusFilter
      const { data: res } = await donationApi.getAll(params)
      setData(res.items)
    } catch { message.error('فشل تحميل التبرعات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [statusFilter])

  const columns = [
    { title: 'رقم الإيصال', dataIndex: 'receiptNumber', key: 'receiptNumber' },
    { title: 'المتبرع', dataIndex: 'donorName', key: 'donorName' },
    { title: 'الجمعية', dataIndex: 'associationName', key: 'associationName' },
    {
      title: 'النوع', dataIndex: 'category', key: 'category',
      render: (v) => <Tag color={v === 'Cash' ? 'green' : 'blue'}>{v === 'Cash' ? 'نقدي' : 'عيني'}</Tag>,
    },
    {
      title: 'المبلغ', dataIndex: 'amount', key: 'amount',
      render: (v) => v ? `${v.toLocaleString()} ريال` : '-',
    },
    {
      title: 'الحالة', dataIndex: 'status', key: 'status',
      render: (v) => <Tag color={statusColors[v]}>{v}</Tag>,
    },
    {
      title: 'التاريخ', dataIndex: 'donationDate', key: 'donationDate',
      render: (v) => new Date(v).toLocaleDateString('ar-SA'),
    },
    {
      title: '', key: 'actions',
      render: (_, r) => <Button icon={<EyeOutlined />} onClick={() => navigate(`/donations/${r.id}`)} />,
    },
  ]

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Title level={4}>التبرعات</Title>
        <Space>
          <Select
            placeholder="تصفية بالحالة"
            allowClear
            style={{ width: 150 }}
            onChange={(v) => setStatusFilter(v)}
            options={[
              { value: 'Pending', label: 'قيد الانتظار' },
              { value: 'Collected', label: 'تم التجميع' },
              { value: 'Delivered', label: 'تم التوصيل' },
              { value: 'Cancelled', label: 'ملغي' },
            ]}
          />
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setModalOpen(true)}>
            إضافة تبرع
          </Button>
        </Space>
      </div>
      <Card>
        <Table dataSource={data} columns={columns} rowKey="id" loading={loading} />
      </Card>
      <CreateDonationModal open={modalOpen} onClose={() => setModalOpen(false)} onSuccess={fetchData} />
    </div>
  )
}
