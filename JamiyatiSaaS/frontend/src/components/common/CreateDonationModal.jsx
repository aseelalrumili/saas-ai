import { useEffect, useState } from 'react'
import { Modal, Form, Input, Select, InputNumber, Button, Space, message } from 'antd'
import { PlusOutlined, MinusCircleOutlined } from '@ant-design/icons'
import { donationApi, donorApi, associationApi, driverApi } from '../../api/endpoints'

export default function CreateDonationModal({ open, onClose, onSuccess }) {
  const [form] = Form.useForm()
  const [loading, setLoading] = useState(false)
  const [associations, setAssociations] = useState([])
  const [donors, setDonors] = useState([])
  const [drivers, setDrivers] = useState([])
  const [category, setCategory] = useState('Cash')

  useEffect(() => {
    if (open) {
      const fetchOptions = async () => {
        try {
          const [aRes, dRes] = await Promise.all([
            associationApi.getAll({ page: 1, pageSize: 100 }),
            donorApi.getAll({ page: 1, pageSize: 100 }),
          ])
          setAssociations(aRes.data.items)
          setDonors(dRes.data.items)
        } catch { message.error('فشل تحميل البيانات') }
      }
      fetchOptions()
    }
  }, [open])

  const handleAssociationChange = async (value) => {
    try {
      const { data: drvRes } = await driverApi.getAll(value, { page: 1, pageSize: 100 })
      setDrivers(drvRes.items)
    } catch {}
  }

  const handleSubmit = async (values) => {
    setLoading(true)
    try {
      await donationApi.create(values)
      message.success('تم إضافة التبرع بنجاح')
      form.resetFields()
      onSuccess()
      onClose()
    } catch (err) {
      message.error(err.response?.data?.message || 'فشل إضافة التبرع')
    } finally {
      setLoading(false)
    }
  }

  return (
    <Modal
      title="إضافة تبرع جديد"
      open={open}
      onCancel={onClose}
      onOk={form.submit}
      confirmLoading={loading}
      width={600}
    >
      <Form form={form} layout="vertical" onFinish={handleSubmit}>
        <Form.Item name="associationId" label="الجمعية" rules={[{ required: true }]}>
          <Select
            showSearch
            placeholder="اختر الجمعية"
            onChange={handleAssociationChange}
            options={associations.map(a => ({ value: a.id, label: a.name }))}
          />
        </Form.Item>
        <Form.Item name="donorId" label="المتبرع" rules={[{ required: true }]}>
          <Select
            showSearch
            placeholder="اختر المتبرع"
            options={donors.map(d => ({ value: d.id, label: d.fullName }))}
          />
        </Form.Item>
        <Form.Item name="category" label="نوع التبرع" rules={[{ required: true }]}>
          <Select
            onChange={(v) => setCategory(v)}
            options={[
              { value: 'Cash', label: 'نقدي' },
              { value: 'InKind', label: 'عيني' },
            ]}
          />
        </Form.Item>
        {category === 'Cash' && (
          <Form.Item name="amount" label="المبلغ" rules={[{ required: true }]}>
            <InputNumber style={{ width: '100%' }} min={0} prefix="ريال" />
          </Form.Item>
        )}
        <Form.Item name="driverId" label="السائق">
          <Select
            allowClear
            placeholder="اختر السائق"
            options={drivers.map(d => ({ value: d.id, label: d.fullName }))}
          />
        </Form.Item>
        <Form.Item name="description" label="الوصف">
          <Input.TextArea rows={3} />
        </Form.Item>
        {category === 'InKind' && (
          <Form.List name="items">
            {(fields, { add, remove }) => (
              <>
                {fields.map(({ key, name, ...rest }) => (
                  <Space key={key} style={{ display: 'flex', marginBottom: 8 }} align="baseline">
                    <Form.Item {...rest} name={[name, 'itemName']} rules={[{ required: true }]}>
                      <Input placeholder="اسم المادة" />
                    </Form.Item>
                    <Form.Item {...rest} name={[name, 'quantity']} rules={[{ required: true }]}>
                      <InputNumber placeholder="الكمية" min={1} />
                    </Form.Item>
                    <Form.Item {...rest} name={[name, 'unit']}>
                      <Input placeholder="الوحدة" style={{ width: 80 }} />
                    </Form.Item>
                    <Form.Item {...rest} name={[name, 'estimatedValue']}>
                      <InputNumber placeholder="القيمة" min={0} />
                    </Form.Item>
                    <MinusCircleOutlined onClick={() => remove(name)} />
                  </Space>
                ))}
                <Button type="dashed" onClick={() => add()} icon={<PlusOutlined />} block>
                  إضافة مادة
                </Button>
              </>
            )}
          </Form.List>
        )}
      </Form>
    </Modal>
  )
}
