layout('plans', 'پلن‌ها');
crudPage({
  endpoint: '/plans', search: false,
  cols: [{ key: 'name', label: 'نام پلن' }, { key: 'durationDays', label: 'مدت (روز)', fmt: v => Number(v).toLocaleString('fa-IR') },
    { key: 'price', label: 'قیمت', fmt: money },
    { key: 'createdAt', label: 'تاریخ ایجاد', fmt: faDate }, { key: 'updatedAt', label: 'آخرین ویرایش', fmt: faDate }, { key: 'isActive', label: 'وضعیت', fmt: v => v ? 'فعال' : 'غیرفعال' }],
  fields: [{ name: 'name', label: 'نام پلن' }, { name: 'durationDays', label: 'مدت (روز)', type: 'number', attrs: 'min="1" max="3650"' },
    { name: 'price', label: 'قیمت (تومان)', type: 'number', attrs: 'min="0"' }]
});
