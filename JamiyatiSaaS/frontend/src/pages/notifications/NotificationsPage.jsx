import { useEffect, useState } from 'react'
import { List, Card, Typography, Button, Tag, message, Badge, Space } from 'antd'
import { CheckOutlined } from '@ant-design/icons'
import { notificationApi } from '../../api/endpoints'

const { Title, Text } = Typography

const typeColors = { Info: 'blue', Success: 'green', Warning: 'orange', Error: 'red' }

export default function NotificationsPage() {
  const [notifications, setNotifications] = useState([])
  const [loading, setLoading] = useState(true)
  const [unreadCount, setUnreadCount] = useState(0)

  const fetchData = async () => {
    setLoading(true)
    try {
      const { data: res } = await notificationApi.getAll({ page: 1, pageSize: 50 })
      setNotifications(res.items)
      const { data: countData } = await notificationApi.getUnreadCount()
      setUnreadCount(countData.count)
    } catch { message.error('فشل تحميل الإشعارات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [])

  const handleMarkAsRead = async (id) => {
    await notificationApi.markAsRead(id)
    fetchData()
  }

  const handleMarkAllAsRead = async () => {
    await notificationApi.markAllAsRead()
    message.success('تم تحديد الكل كمقروء')
    fetchData()
  }

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Space>
          <Title level={4} style={{ margin: 0 }}>الإشعارات</Title>
          {unreadCount > 0 && <Badge count={unreadCount} />}
        </Space>
        {unreadCount > 0 && (
          <Button icon={<CheckOutlined />} onClick={handleMarkAllAsRead}>
            تحديد الكل كمقروء
          </Button>
        )}
      </div>
      <Card>
        <List
          loading={loading}
          dataSource={notifications}
          renderItem={(item) => (
            <List.Item
              style={{ background: item.isRead ? 'transparent' : '#f6f8ff', padding: '12px 16px', borderRadius: 8, marginBottom: 4 }}
              actions={[
                !item.isRead && (
                  <Button type="link" size="small" onClick={() => handleMarkAsRead(item.id)}>
                    تحديد كمقروء
                  </Button>
                ),
              ]}
            >
              <List.Item.Meta
                title={
                  <Space>
                    <Tag color={typeColors[item.type]}>{item.type}</Tag>
                    <Text strong>{item.title}</Text>
                  </Space>
                }
                description={
                  <div>
                    <Text>{item.message}</Text>
                    <br />
                    <Text type="secondary" style={{ fontSize: 12 }}>{new Date(item.createdAt).toLocaleString('ar-SA')}</Text>
                  </div>
                }
              />
            </List.Item>
          )}
        />
      </Card>
    </div>
  )
}
