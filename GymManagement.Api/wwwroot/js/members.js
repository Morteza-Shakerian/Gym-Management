layout('members', 'اعضا');
crudPage({
  endpoint: '/members', search: true,
  cols: [{ key: 'firstName', label: 'نام' }, { key: 'lastName', label: 'نام خانوادگی' }, { key: 'phoneNumber', label: 'موبایل' },
    { key: 'trainerName', label: 'مربی' },
    { key: 'createdAt', label: 'تاریخ ثبت‌نام', fmt: faDate },
    { key: 'updatedAt', label: 'آخرین ویرایش', fmt: faDate },
    { key: 'isActive', label: 'وضعیت', fmt: v => v ? 'فعال' : 'غیرفعال' }],
  fields: [{ name: 'firstName', label: 'نام' }, { name: 'lastName', label: 'نام خانوادگی' },
    { name: 'phoneNumber', label: 'موبایل (09xxxxxxxxx)', attrs: 'pattern="09[0-9]{9}" maxlength="11"' },
    {
      name: 'trainerId', label: 'مربی', type: 'select',
      loadOptions: async () => {
        const trainers = await api('/trainers');
        return trainers.filter(t => t.isActive).map(t => ({ value: t.id, label: `${t.firstName} ${t.lastName}` }));
      }
    }]
});
