import { useEffect, useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { Card, Descriptions, Table, Button, Space, Typography, Tag, message, Modal, Form, Input } from 'antd'
import { PlusOutlined, ArrowLeftOutlined, DeleteOutlined } from '@ant-design/icons'
import { associationApi, supervisorApi, driverApi } from '../../api/endpoints'

const { Title } = Typography

export default function AssociationDetail() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [association, setAssociation] = useState(null)
  const [supervisors, setSupervisors] = useState([])
  const [drivers, setDrivers] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalType, setModalType] = useState(null)
  const [form] = Form.useForm()

  const fetchData = async () => {
    setLoading(true)
    try {
      const [assocRes, supRes, drvRes] = await Promise.all([
        associationApi.getById(id),
        supervisorApi.getAll(id, { page: 1, pageSize: 100 }),
        driverApi.getAll(id, { page: 1, pageSize: 100 }),
      ])
      setAssociation(assocRes.data)
      setSupervisors(supRes.data.items)
      setDrivers(drvRes.data.items)
    } catch { message.error('فشل تحميل البيانات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [id])

  const handleCreateMember = async (values) => {
    try {
      if (modalType === 'supervisor') {
        await supervisorApi.create(id, values)
        message.success('تمت إضافة المشرف')
      } else {
        await driverApi.create(id, values)
        message.success('تمت إضافة السائق')
      }
      setModalType(null)
      form.resetFields()
      fetchData()
    } catch { message.error('فشل العملية') }
  }

  const handleDelete = async (type, memberId) => {
    try {
      if (type === 'supervisor') await supervisorApi.delete(id, memberId)
      else await driverApi.delete(id, memberId)
      message.success('تم الحذف')
      fetchData()
    } catch { message.error('فشل الحذف') }
  }

  if (loading || !association) return null

  const supColumns = [
    { title: 'الاسم', dataIndex: 'fullName' },
    { title: 'البريد', dataIndex: 'email' },
    { title: 'الهاتف', dataIndex: 'phoneNumber' },
    { title: 'المنصب', dataIndex: 'position' },
    {
      title: 'رئيسي', dataIndex: 'isPrimary',
      render: (v) => <Tag color={v ? 'blue' : 'default'}>{v ? 'نعم' : 'لا'}</Tag>,
    },
    {
      title: '', render: (_, r) => (
        <Button icon={<DeleteOutlined />} danger size="small" onClick={() => handleDelete('supervisor', r.id)} />
      ),
    },
  ]

  const drvColumns = [
    { title: 'الاسم', dataIndex: 'fullName' },
    { title: 'البريد', dataIndex: 'email' },
    { title: 'رقم الرخصة', dataIndex: 'licenseNumber' },
    { title: 'لوحة السيارة', dataIndex: 'vehiclePlate' },
    {
      title: 'متاح', dataIndex: 'isAvailable',
      render: (v) => <Tag color={v ? 'green' : 'red'}>{v ? 'نعم' : 'لا'}</Tag>,
    },
    {
      title: '', render: (_, r) => (
        <Button icon={<DeleteOutlined />} danger size="small" onClick={() => handleDelete('driver', r.id)} />
      ),
    },
  ]

  return (
    <div>
      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ArrowLeftOutlined />} onClick={() => navigate('/associations')}>عودة</Button>
      </Space>
      <Card title={association.name} style={{ marginBottom: 16 }}>
        <Descriptions column={2}>
          <Descriptions.Item label="الوصف">{association.description}</Descriptions.Item>
          <Descriptions.Item label="المدينة">{association.city}</Descriptions.Item>
          <Descriptions.Item label="العنوان">{association.address}</Descriptions.Item>
          <Descriptions.Item label="الهاتف">{association.phoneNumber}</Descriptions.Item>
          <Descriptions.Item label="البريد">{association.email}</Descriptions.Item>
          <Descriptions.Item label="الحالة">
            <Tag color={association.isActive ? 'green' : 'red'}>{association.isActive ? 'نشط' : 'غير نشط'}</Tag>
          </Descriptions.Item>
        </Descriptions>
      </Card>

      <Card
        title="المشرفون"
        extra={<Button type="primary" icon={<PlusOutlined />} onClick={() => { setModalType('supervisor'); form.resetFields() }}>إضافة مشرف</Button>}
        style={{ marginBottom: 16 }}
      >
        <Table dataSource={supervisors} columns={supColumns} rowKey="id" pagination={false} />
      </Card>

      <Card
        title="السائقون"
        extra={<Button type="primary" icon={<PlusOutlined />} onClick={() => { setModalType('driver'); form.resetFields() }}>إضافة سائق</Button>}
      >
        <Table dataSource={drivers} columns={drvColumns} rowKey="id" pagination={false} />
      </Card>

      <Modal
        title={modalType === 'supervisor' ? 'إضافة مشرف' : 'إضافة سائق'}
        open={!!modalType}
        onCancel={() => setModalType(null)}
        onOk={form.submit}
      >
        <Form form={form} layout="vertical" onFinish={handleCreateMember}>
          <Form.Item name="fullName" label="الاسم الكامل" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="email" label="البريد الإلكتروني" rules={[{ required: true, type: 'email' }]}>
            <Input />
          </Form.Item>
          <Form.Item name="password" label="كلمة المرور" rules={[{ required: true, min: 8 }]}>
            <Input.Password />
          </Form.Item>
          <Form.Item name="phoneNumber" label="رقم الهاتف" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          {modalType === 'supervisor' && (
            <>
              <Form.Item name="position" label="المنصب"><Input /></Form.Item>
              <Form.Item name="isPrimary" label="مشرف رئيسي" valuePropName="checked">
                <Input type="checkbox" />
              </Form.Item>
            </>
          )}
          {modalType === 'driver' && (
            <>
              <Form.Item name="licenseNumber" label="رقم الرخصة"><Input /></Form.Item>
              <Form.Item name="vehiclePlate" label="لوحة السيارة"><Input /></Form.Item>
              <Form.Item name="vehicleModel" label="طراز السيارة"><Input /></Form.Item>
            </>
          )}
        </Form>
      </Modal>
    </div>
  )
}
