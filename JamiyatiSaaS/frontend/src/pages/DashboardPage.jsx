import { useEffect, useState } from 'react'
import { Row, Col, Card, Statistic, Typography } from 'antd'
import {
  TeamOutlined, HeartOutlined, UserOutlined, CarOutlined,
  DollarOutlined, ClockCircleOutlined, CheckCircleOutlined,
} from '@ant-design/icons'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts'
import { dashboardApi } from '../api/endpoints'

const { Title } = Typography

export default function DashboardPage() {
  const [stats, setStats] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const { data } = await dashboardApi.getStats()
        setStats(data)
      } catch (err) {
        console.error('Failed to fetch dashboard stats', err)
      } finally {
        setLoading(false)
      }
    }
    fetchStats()
  }, [])

  if (loading) return null

  return (
    <div>
      <Title level={4}>لوحة التحكم</Title>
      <Row gutter={[16, 16]}>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="الجمعيات" value={stats?.totalAssociations || 0} prefix={<TeamOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="المشرفون" value={stats?.activeSupervisors || 0} prefix={<UserOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="السائقون" value={stats?.activeDrivers || 0} prefix={<CarOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="المتبرعون" value={stats?.totalDonors || 0} prefix={<HeartOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="إجمالي التبرعات" value={stats?.totalDonations || 0} prefix={<DollarOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="التبرعات النقدية" value={`${(stats?.totalCashDonations || 0).toLocaleString()} ريال`} prefix={<DollarOutlined />} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="قيد الانتظار" value={stats?.pendingDonations || 0} prefix={<ClockCircleOutlined />} valueStyle={{ color: '#faad14' }} /></Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card><Statistic title="تم التوصيل" value={stats?.deliveredDonations || 0} prefix={<CheckCircleOutlined />} valueStyle={{ color: '#52c41a' }} /></Card>
        </Col>
      </Row>

      <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
        <Col xs={24} lg={16}>
          <Card title="التبرعات الشهرية">
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={stats?.monthlyDonations || []}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="month" />
                <YAxis />
                <Tooltip />
                <Bar dataKey="cashAmount" name="نقدي" fill="#1677ff" />
                <Bar dataKey="inKindCount" name="عيني" fill="#52c41a" />
              </BarChart>
            </ResponsiveContainer>
          </Card>
        </Col>
        <Col xs={24} lg={8}>
          <Card title="أفضل الجمعيات">
            {stats?.topAssociations?.map((a, i) => (
              <div key={a.associationId} style={{ display: 'flex', justifyContent: 'space-between', padding: '8px 0', borderBottom: '1px solid #f0f0f0' }}>
                <span>{i + 1}. {a.associationName}</span>
                <span style={{ fontWeight: 'bold' }}>{a.totalCashAmount.toLocaleString()} ريال</span>
              </div>
            ))}
          </Card>
        </Col>
      </Row>
    </div>
  )
}
