import { useState } from 'react'
import { Form, Input, Button, Card, Typography, message } from 'antd'
import { LockOutlined, MailOutlined, GlobalOutlined } from '@ant-design/icons'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'

const { Title, Text } = Typography

export default function LoginPage() {
  const [loading, setLoading] = useState(false)
  const { login } = useAuth()
  const navigate = useNavigate()

  const onFinish = async (values) => {
    setLoading(true)
    try {
      await login(values.email, values.password, values.tenantSlug)
      message.success('تم تسجيل الدخول بنجاح')
      navigate('/')
    } catch (err) {
      message.error(err.response?.data?.message || 'فشل تسجيل الدخول')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Card style={{ width: 400 }}>
      <div style={{ textAlign: 'center', marginBottom: 24 }}>
        <Title level={3}>جمعياتي</Title>
        <Text type="secondary">تسجيل الدخول إلى لوحة التحكم</Text>
      </div>
      <Form layout="vertical" onFinish={onFinish} autoComplete="off">
        <Form.Item name="tenantSlug" rules={[{ required: true, message: 'الرجاء إدخال معرف المنظمة' }]}>
          <Input prefix={<GlobalOutlined />} placeholder="معرف المنظمة" size="large" />
        </Form.Item>
        <Form.Item name="email" rules={[{ required: true, type: 'email', message: 'الرجاء إدخال البريد الإلكتروني' }]}>
          <Input prefix={<MailOutlined />} placeholder="البريد الإلكتروني" size="large" />
        </Form.Item>
        <Form.Item name="password" rules={[{ required: true, message: 'الرجاء إدخال كلمة المرور' }]}>
          <Input.Password prefix={<LockOutlined />} placeholder="كلمة المرور" size="large" />
        </Form.Item>
        <Form.Item>
          <Button type="primary" htmlType="submit" loading={loading} block size="large">
            تسجيل الدخول
          </Button>
        </Form.Item>
      </Form>
      <div style={{ textAlign: 'center' }}>
        <Text>ليس لديك حساب؟ </Text>
        <Link to="/register">إنشاء حساب جديد</Link>
      </div>
    </Card>
  )
}
