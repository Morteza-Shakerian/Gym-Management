layout('trainers', 'مربیان');
crudPage({
  endpoint: '/trainers', search: true,
  cols: [{ key: 'firstName', label: 'نام' }, { key: 'lastName', label: 'نام خانوادگی' }, { key: 'phoneNumber', label: 'موبایل' },
    { key: 'createdAt', label: 'تاریخ ثبت‌نام', fmt: faDate },
    { key: 'updatedAt', label: 'آخرین ویرایش', fmt: faDate },
    { key: 'isActive', label: 'وضعیت', fmt: v => v ? 'فعال' : 'غیرفعال' }],
  fields: [{ name: 'firstName', label: 'نام' }, { name: 'lastName', label: 'نام خانوادگی' },
    { name: 'phoneNumber', label: 'موبایل (09xxxxxxxxx)', attrs: 'pattern="09[0-9]{9}" maxlength="11"' }]
});
