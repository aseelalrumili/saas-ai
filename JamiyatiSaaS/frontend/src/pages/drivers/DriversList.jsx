import { useEffect, useState } from 'react'
import { Table, Button, Tag, Card, Typography, Select, message } from 'antd'
import { useNavigate } from 'react-router-dom'
import { driverApi, associationApi } from '../../api/endpoints'

const { Title } = Typography

export default function DriversList() {
  const [data, setData] = useState([])
  const [associations, setAssociations] = useState([])
  const [loading, setLoading] = useState(true)
  const [assocFilter, setAssocFilter] = useState(null)
  const navigate = useNavigate()

  const fetchData = async () => {
    setLoading(true)
    try {
      const assocRes = await associationApi.getAll({ page: 1, pageSize: 100 })
      setAssociations(assocRes.data.items)
      if (assocRes.data.items.length > 0) {
        const aid = assocFilter || assocRes.data.items[0].id
        const drvRes = await driverApi.getAll(aid, { page: 1, pageSize: 100 })
        setData(drvRes.data.items)
      }
    } catch { message.error('فشل تحميل البيانات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [assocFilter])

  const handleToggleAvailability = async (id) => {
    try {
      await driverApi.toggleAvailability(assocFilter, id)
      message.success('تم تغيير الحالة')
      fetchData()
    } catch { message.error('فشلت العملية') }
  }

  const columns = [
    { title: 'الاسم', dataIndex: 'fullName' },
    { title: 'البريد', dataIndex: 'email' },
    { title: 'رقم الرخصة', dataIndex: 'licenseNumber' },
    { title: 'لوحة السيارة', dataIndex: 'vehiclePlate' },
    { title: 'طراز السيارة', dataIndex: 'vehicleModel' },
    {
      title: 'متاح', dataIndex: 'isAvailable',
      render: (v, r) => <Tag color={v ? 'green' : 'red'} style={{ cursor: 'pointer' }} onClick={() => handleToggleAvailability(r.id)}>{v ? 'نعم' : 'لا'}</Tag>,
    },
  ]

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Title level={4}>السائقون</Title>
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
