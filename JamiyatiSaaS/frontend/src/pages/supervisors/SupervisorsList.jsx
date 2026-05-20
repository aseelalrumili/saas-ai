import { useEffect, useState } from 'react'
import { Table, Button, Tag, Card, Typography, Select, message } from 'antd'
import { supervisorApi, associationApi } from '../../api/endpoints'

const { Title } = Typography

export default function SupervisorsList() {
  const [data, setData] = useState([])
  const [associations, setAssociations] = useState([])
  const [loading, setLoading] = useState(true)
  const [assocFilter, setAssocFilter] = useState(null)

  const fetchData = async () => {
    setLoading(true)
    try {
      const assocRes = await associationApi.getAll({ page: 1, pageSize: 100 })
      setAssociations(assocRes.data.items)
      if (assocRes.data.items.length > 0) {
        const aid = assocFilter || assocRes.data.items[0].id
        const supRes = await supervisorApi.getAll(aid, { page: 1, pageSize: 100 })
        setData(supRes.data.items)
      }
    } catch { message.error('فشل تحميل البيانات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [assocFilter])

  const columns = [
    { title: 'الاسم', dataIndex: 'fullName' },
    { title: 'البريد', dataIndex: 'email' },
    { title: 'الهاتف', dataIndex: 'phoneNumber' },
    { title: 'المنصب', dataIndex: 'position' },
    {
      title: 'رئيسي', dataIndex: 'isPrimary',
      render: (v) => <Tag color={v ? 'blue' : 'default'}>{v ? 'نعم' : 'لا'}</Tag>,
    },
  ]

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Title level={4}>المشرفون</Title>
        <Select
          placeholder="اختر الجمعية"
          style={{ width: 250 }}
          onChange={(v) => setAssocFilter(v)}
          value={assocFilter}
          options={associations.map(a => ({ value: a.id, label: a.name }))}
        />
      </div>
      <Card>
        <Table dataSource={data} columns={columns} rowKey="id" loading={loading} />
      </Card>
    </div>
  )
}
