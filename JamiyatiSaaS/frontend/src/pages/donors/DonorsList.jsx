import { useEffect, useState } from 'react'
import { Table, Button, Modal, Form, Input, Space, Card, message, Typography, Checkbox } from 'antd'
import { PlusOutlined, EditOutlined, DeleteOutlined } from '@ant-design/icons'
import { donorApi } from '../../api/endpoints'

const { Title } = Typography

export default function DonorsList() {
  const [data, setData] = useState([])
  const [loading, setLoading] = useState(true)
  const [modalOpen, setModalOpen] = useState(false)
  const [editing, setEditing] = useState(null)
  const [form] = Form.useForm()

  const fetchData = async () => {
    setLoading(true)
    try {
      const { data: res } = await donorApi.getAll({ page: 1, pageSize: 100 })
      setData(res.items)
    } catch { message.error('فشل تحميل المتبرعين') }
    finally { setLoading(false) }
  }

  useEffect(() => { fetchData() }, [])

  const handleSubmit = async (values) => {
    try {
      if (editing) {
        await donorApi.update(editing.id, values)
        message.success('تم التحديث')
      } else {
        await donorApi.create(values)
        message.success('تمت الإضافة')
      }
      setModalOpen(false)
      setEditing(null)
      form.resetFields()
      fetchData()
    } catch { message.error('فشل العملية') }
  }

  const handleDelete = (id) => {
    Modal.confirm({
      title: 'تأكيد الحذف',
      content: 'هل أنت متأكد؟',
      onOk: async () => { await donorApi.delete(id); message.success('تم الحذف'); fetchData() },
    })
  }

  const columns = [
    { title: 'الاسم', dataIndex: 'fullName' },
    { title: 'البريد', dataIndex: 'email' },
    { title: 'الهاتف', dataIndex: 'phoneNumber' },
    { title: 'عدد التبرعات', dataIndex: 'donationCount' },
    {
      title: 'إجمالي التبرعات', dataIndex: 'totalDonations',
      render: (v) => v ? `${v.toLocaleString()} ريال` : '-',
    },
    {
      title: 'مجهول', dataIndex: 'isAnonymous',
      render: (v) => v ? 'نعم' : 'لا',
    },
    {
      title: '', render: (_, r) => (
        <Space>
          <Button icon={<EditOutlined />} onClick={() => { setEditing(r); form.setFieldsValue(r); setModalOpen(true) }} />
          <Button icon={<DeleteOutlined />} danger onClick={() => handleDelete(r.id)} />
        </Space>
      ),
    },
  ]

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
        <Title level={4}>المتبرعون</Title>
        <Button type="primary" icon={<PlusOutlined />} onClick={() => { setEditing(null); form.resetFields(); setModalOpen(true) }}>
          إضافة متبرع
        </Button>
      </div>
      <Card>
        <Table dataSource={data} columns={columns} rowKey="id" loading={loading} />
      </Card>
      <Modal
        title={editing ? 'تعديل متبرع' : 'إضافة متبرع'}
        open={modalOpen}
        onCancel={() => { setModalOpen(false); setEditing(null) }}
        onOk={form.submit}
      >
        <Form form={form} layout="vertical" onFinish={handleSubmit}>
          <Form.Item name="fullName" label="الاسم" rules={[{ required: true }]}><Input /></Form.Item>
          <Form.Item name="email" label="البريد"><Input /></Form.Item>
          <Form.Item name="phoneNumber" label="الهاتف"><Input /></Form.Item>
          <Form.Item name="address" label="العنوان"><Input /></Form.Item>
          <Form.Item name="isAnonymous" label="متبرع مجهول" valuePropName="checked">
            <Checkbox />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  )
}
