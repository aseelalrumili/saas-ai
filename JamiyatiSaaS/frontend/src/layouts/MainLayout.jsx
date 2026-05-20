import { Outlet, Navigate } from 'react-router-dom'
import { Layout, Menu, Button, Badge, Dropdown, Avatar, Typography } from 'antd'
import {
  DashboardOutlined,
  TeamOutlined,
  HeartOutlined,
  UserOutlined,
  CarOutlined,
  BellOutlined,
  FileTextOutlined,
  LogoutOutlined,
  SettingOutlined,
} from '@ant-design/icons'
import { useNavigate, useLocation } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'
import { useEffect, useState } from 'react'
import { notificationApi } from '../api/endpoints'

const { Header, Sider, Content } = Layout
const { Text } = Typography

const menuItems = [
  { key: '/', icon: <DashboardOutlined />, label: 'لوحة التحكم' },
  { key: '/associations', icon: <TeamOutlined />, label: 'الجمعيات' },
  { key: '/donations', icon: <HeartOutlined />, label: 'التبرعات' },
  { key: '/donors', icon: <UserOutlined />, label: 'المتبرعون' },
  { key: '/supervisors', icon: <SettingOutlined />, label: 'المشرفون' },
  { key: '/drivers', icon: <CarOutlined />, label: 'السائقون' },
  { key: '/notifications', icon: <BellOutlined />, label: 'الإشعارات' },
  { key: '/reports', icon: <FileTextOutlined />, label: 'التقارير' },
]

export default function MainLayout() {
  const navigate = useNavigate()
  const location = useLocation()
  const { user, logout } = useAuth()
  const [unreadCount, setUnreadCount] = useState(0)
  const [collapsed, setCollapsed] = useState(false)

  useEffect(() => {
    const fetchCount = async () => {
      try {
        const { data } = await notificationApi.getUnreadCount()
        setUnreadCount(data.count)
      } catch {}
    }
    fetchCount()
    const interval = setInterval(fetchCount, 30000)
    return () => clearInterval(interval)
  }, [])

  const handleLogout = async () => {
    await logout()
    navigate('/login')
  }

  const userMenu = (
    <Menu items={[
      { key: 'profile', icon: <UserOutlined />, label: user?.fullName },
      { type: 'divider' },
      { key: 'logout', icon: <LogoutOutlined />, label: 'تسجيل الخروج', onClick: handleLogout },
    ]} />
  )

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Sider collapsible collapsed={collapsed} onCollapse={setCollapsed} theme="light">
        <div style={{ height: 64, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
          <Text strong style={{ fontSize: collapsed ? 14 : 18 }}>
            {collapsed ? 'ج' : 'جمعياتي'}
          </Text>
        </div>
        <Menu
          mode="inline"
          selectedKeys={[location.pathname]}
          items={menuItems.map(item => ({
            ...item,
            label: item.key === '/notifications' ? (
              <Badge count={unreadCount} size="small">{item.label}</Badge>
            ) : item.label,
          }))}
          onClick={({ key }) => navigate(key)}
        />
      </Sider>
      <Layout>
        <Header style={{ background: '#fff', padding: '0 24px', display: 'flex', justifyContent: 'flex-end', alignItems: 'center' }}>
          <Dropdown overlay={userMenu} placement="bottomLeft">
            <div style={{ cursor: 'pointer', display: 'flex', alignItems: 'center', gap: 8 }}>
              <Badge count={unreadCount} size="small">
                <BellOutlined style={{ fontSize: 18 }} onClick={() => navigate('/notifications')} />
              </Badge>
              <Avatar icon={<UserOutlined />} />
              <Text>{user?.fullName}</Text>
            </div>
          </Dropdown>
        </Header>
        <Content style={{ margin: 24 }}>
          <Outlet />
        </Content>
      </Layout>
    </Layout>
  )
}
