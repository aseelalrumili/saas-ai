import { useState } from 'react'
import { Form, Input, Button, Card, Typography, message } from 'antd'
import { UserOutlined, LockOutlined, MailOutlined, PhoneOutlined, GlobalOutlined } from '@ant-design/icons'
import { useNavigate, Link } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'

const { Title, Text } = Typography

export default function RegisterPage() {
  const [loading, setLoading] = useState(false)
  const { register } = useAuth()
  const navigate = useNavigate()

  const onFinish = async (values) => {
    setLoading(true)
    try {
      await register(values)
      message.success('تم إنشاء الحساب بنجاح')
      navigate('/')
    } catch (err) {
      message.error(err.response?.data?.message || 'فشل إنشاء الحساب')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Card style={{ width: 450 }}>
      <div style={{ textAlign: 'center', marginBottom: 24 }}>
        <Title level={3}>إنشاء حساب جديد</Title>
        <Text type="secondary">سجل منظمتك الجديدة في منصة جمعياتي</Text>
      </div>
      <Form layout="vertical" onFinish={onFinish} autoComplete="off">
        <Form.Item name="tenantName" rules={[{ required: true, message: 'الرجاء إدخال اسم المنظمة' }]}>
          <Input prefix={<GlobalOutlined />} placeholder="اسم المنظمة" size="large" />
        </Form.Item>
        <Form.Item name="tenantSlug" rules={[{ required: true, message: 'الرجاء إدخال معرف المنظمة' }]}>
          <Input prefix={<GlobalOutlined />} placeholder="معرف المنظمة (أحرف لاتينية)" size="large" />
        </Form.Item>
        <Form.Item name="fullName" rules={[{ required: true, message: 'الرجاء إدخال الاسم الكامل' }]}>
          <Input prefix={<UserOutlined />} placeholder="الاسم الكامل" size="large" />
        </Form.Item>
        <Form.Item name="email" rules={[{ required: true, type: 'email', message: 'الرجاء إدخال البريد الإلكتروني' }]}>
          <Input prefix={<MailOutlined />} placeholder="البريد الإلكتروني" size="large" />
        </Form.Item>
        <Form.Item name="phoneNumber" rules={[{ required: true, message: 'الرجاء إدخال رقم الهاتف' }]}>
          <Input prefix={<PhoneOutlined />} placeholder="رقم الهاتف" size="large" />
        </Form.Item>
        <Form.Item name="password" rules={[{ required: true, min: 8, message: 'كلمة المرور يجب أن تكون 8 أحرف على الأقل' }]}>
          <Input.Password prefix={<LockOutlined />} placeholder="كلمة المرور" size="large" />
        </Form.Item>
        <Form.Item>
          <Button type="primary" htmlType="submit" loading={loading} block size="large">
            إنشاء الحساب
          </Button>
        </Form.Item>
      </Form>
      <div style={{ textAlign: 'center' }}>
        <Text>لديك حساب بالفعل؟ </Text>
        <Link to="/login">تسجيل الدخول</Link>
      </div>
    </Card>
  )
}
