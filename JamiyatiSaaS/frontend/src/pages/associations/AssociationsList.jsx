import { useEffect, useState } from 'react'
import { Table, Button, Modal, Form, Input, Space, Card, message, Typography, Tag } from 'antd'
import { PlusOutlined, EditOutlined, DeleteOutlined, EyeOutlined } from '@ant-design/icons'
import { useNavigate } from 'react-router-dom'
import { associationApi } from '../../api/endpoints'

const { Title } = Typography

export default function AssociationsList() {
  const [data, setData] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [editing, setEditing] = useState(null)
  const [form] = Form.useForm()
  const navigate = useNavigate()

  const fetchData = async () => {
    setLoading(true)
    try {
      const { data: res } = await associationApi.getAll({ page: 1, pageSize: 100 })
      setData(res.items)
    } catch { message.error('فشل تحميل البيانات') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [])

  const handleSubmit = async (values) => {
    try {
      if (editing) {
        await associationApi.update(editing.id, { ...values, isActive: editing.isActive })
        message.success('تم التحديث بنجاح')
      } else {
        await associationApi.create(values)
        message.success('تمت الإضافة بنجاح')
      }
      setModalOpen(false)
      setEditing(null)
      form.resetFields()
      fetchData()
    } catch { message.error('فشل العملية') }
  }

  const handleDelete = async (id) => {
    Modal.confirm({
      title: 'تأكيد الحذف',
      content: 'هل أنت متأكد من حذف هذه الجمعية؟',
      onOk: async () => {
        await associationApi.delete(id)
        message.success('تم الحذف بنجاح')
        fetchData()
      },
    })
  }

  const openEdit = (record) => {
    setEditing(record)
    form.setFieldsValue(record)
    setModalOpen(true)
  }

  const columns = [
    { title: 'الاسم', dataIndex: 'name', key: 'name' },
    { title: 'المدينة', dataIndex: 'city', key: 'city' },
    { title: 'الهاتف', dataIndex: 'phoneNumber', key: 'phoneNumber' },
    { title: 'المشرفون', dataIndex: 'supervisorCount', key: 'supervisorCount' },
    { title: 'السائقون', dataIndex: 'driverCount', key: 'driverCount' },
    { title: 'التبرعات', dataIndex: 'donationCount', key: 'donationCount' },
    {
      title: 'الحالة', dataIndex: 'isActive', key: 'isActive',
      render: (v) => <Tag color={v ? 'green' : 'red'}>{v ? 'نشط' : 'غير نشط'}</Tag>,
    },
    {
      title: '', key: 'actions',
      render: (_, r) => (
        <Space>
          <Button icon={<EyeOutlined />} onClick={() => navigate(`/associations/${r.id}`)} />
          <Button icon={<EditOutlined />} onClick={() => openEdit(r)} />
          <Button icon={<DeleteOutlined />} danger onClick={() => handleDelete(r.id)} />
        </Space>
      ),
    },
  ]

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Title level={4}>الجمعيات</Title>
        <Button type="primary" icon={<PlusOutlined />} onClick={() => { setEditing(null); form.resetFields(); setModalOpen(true) }}>
          إضافة جمعية
        </Button>
      </div>
      <Card>
        <Table dataSource={data} columns={columns} rowKey="id" loading={loading} />
      </Card>
      <Modal
        title={editing ? 'تعديل جمعية' : 'إضافة جمعية'}
        open={modalOpen}
        onCancel={() => { setModalOpen(false); setEditing(null) }}
        onOk={form.submit}
      >
        <Form form={form} layout="vertical" onFinish={handleSubmit}>
          <Form.Item name="name" label="الاسم" rules={[{ required: true }]}>
            <Input />
          </Form.Item>
          <Form.Item name="description" label="الوصف">
            <Input.TextArea rows={3} />
          </Form.Item>
          <Form.Item name="city" label="المدينة">
            <Input />
          </Form.Item>
          <Form.Item name="address" label="العنوان">
            <Input />
          </Form.Item>
          <Form.Item name="phoneNumber" label="رقم الهاتف">
            <Input />
          </Form.Item>
          <Form.Item name="email" label="البريد الإلكتروني">
            <Input type="email" />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  )
}
