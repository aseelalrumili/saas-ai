import { useEffect, useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { Card, Descriptions, Tag, Button, Space, Typography, message, Select } from 'antd'
import { ArrowLeftOutlined } from '@ant-design/icons'
import { donationApi } from '../../api/endpoints'

const { Title } = Typography

const statusColors = {
  Pending: 'orange', Collected: 'blue', Delivered: 'green', Cancelled: 'red',
}

const statusOptions = [
  { value: 'Collected', label: 'تم التجميع' },
  { value: 'Delivered', label: 'تم التوصيل' },
  { value: 'Cancelled', label: 'ملغي' },
]

export default function DonationDetail() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [donation, setDonation] = useState(null)
  const [loading, setLoading] = useState(true)

  const fetchData = async () => {
    try {
      const { data } = await donationApi.getById(id)
      setDonation(data)
    } catch { message.error('فشل تحميل التبرع') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [id])

  const handleStatusChange = async (status) => {
    try {
      await donationApi.updateStatus(id, status)
      message.success('تم تحديث الحالة')
      fetchData()
    } catch { message.error('فشل تحديث الحالة') }
  }

  if (loading || !donation) return null

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ArrowLeftOutlined />} onClick={() => navigate('/donations')}>عودة</Button>
      </Space>
      <Card title={`تبرع رقم ${donation.id}`}>
        <Descriptions column={2}>
          <Descriptions.Item label="المتبرع">{donation.donorName}</Descriptions.Item>
          <Descriptions.Item label="الجمعية">{donation.associationName}</Descriptions.Item>
          <Descriptions.Item label="السائق">{donation.driverName || '-'}</Descriptions.Item>
          <Descriptions.Item label="النوع">
            <Tag color={donation.category === 'Cash' ? 'green' : 'blue'}>
              {donation.category === 'Cash' ? 'نقدي' : 'عيني'}
            </Tag>
          </Descriptions.Item>
          <Descriptions.Item label="المبلغ">{donation.amount ? `${donation.amount.toLocaleString()} ريال` : '-'}</Descriptions.Item>
          <Descriptions.Item label="رقم الإيصال">{donation.receiptNumber || '-'}</Descriptions.Item>
          <Descriptions.Item label="تاريخ التبرع">{new Date(donation.donationDate).toLocaleDateString('ar-SA')}</Descriptions.Item>
          <Descriptions.Item label="تاريخ التجميع">{donation.collectionDate ? new Date(donation.collectionDate).toLocaleDateString('ar-SA') : '-'}</Descriptions.Item>
          <Descriptions.Item label="تاريخ التوصيل">{donation.deliveryDate ? new Date(donation.deliveryDate).toLocaleDateString('ar-SA') : '-'}</Descriptions.Item>
          <Descriptions.Item label="الحالة">
            <Tag color={statusColors[donation.status]}>{donation.status}</Tag>
            {donation.status !== 'Cancelled' && (
              <Select
                size="small"
                style={{ width: 140, marginRight: 8 }}
                placeholder="تغيير الحالة"
                onChange={handleStatusChange}
                options={statusOptions.filter(o => o.value !== donation.status)}
              />
            )}
          </Descriptions.Item>
        </Descriptions>
        {donation.description && (
          <div style={{ marginTop: 16 }}>
            <Title level={5}>الوصف</Title>
            <p>{donation.description}</p>
          </div>
        )}
        {donation.notes && (
          <div style={{ marginTop: 16 }}>
            <Title level={5}>ملاحظات</Title>
            <p>{donation.notes}</p>
          </div>
        )}
        {donation.items?.length > 0 && (
          <div style={{ marginTop: 16 }}>
            <Title level={5}>المواد العينية</Title>
            {donation.items.map((item) => (
              <div key={item.id} style={{ display: 'flex', gap: 16, padding: '8px 0', borderBottom: '1px solid #f0f0f0' }}>
                <span><strong>{item.itemName}</strong></span>
                <span>الكمية: {item.quantity} {item.unit}</span>
                {item.estimatedValue && <span>القيمة: {item.estimatedValue.toLocaleString()} ريال</span>}
              </div>
            ))}
          </div>
        )}
      </Card>
    </div>
  )
}
