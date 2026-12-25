layout('subscriptions', 'اشتراک‌ها');
const ST = { Pending: 'در انتظار شروع', Active: 'فعال', Expired: 'منقضی', Cancelled: 'لغوشده' };
$('#main').innerHTML = `<div class="bar"><button class="btn" id="add">+ ثبت اشتراک</button></div>
<table><thead><tr><th>عضو</th><th>پلن</th><th>قیمت</th><th>شروع</th><th>پایان</th><th>وضعیت</th><th>تاریخ ثبت</th><th>آخرین ویرایش</th><th></th></tr></thead><tbody id="rows"></tbody></table>
<dialog id="dlg"><form id="f"><h3>ثبت اشتراک جدید</h3>
<label>عضو<select id="m" required></select></label><label>پلن<select id="p" required></select></label>
<label>تاریخ شروع (خالی = امروز)<input type="date" id="d"><small id="dp"></small></label>
<p class="err" id="fe"></p><div class="row"><button class="btn">ثبت</button><button type="button" class="btn ghost" id="cx">انصراف</button></div></form></dialog>`;
let data = [];
async function load() {
  try { data = await api('/subscriptions'); draw(); } catch (e) { toast(errText(e), true); }
}
function draw() {
  $('#rows').innerHTML = data.map(s => `<tr><td>${esc(s.memberName)}</td><td>${esc(s.planName)}</td><td>${money(s.price)}</td>
  <td>${faDate(s.startDate)}</td><td>${faDate(s.endDate)}</td><td><span class="tag ${s.status}">${ST[s.status]}</span></td><td>${faDate(s.createdAt)}</td><td>${faDate(s.updatedAt)}</td>
  <td class="act">${s.status === 'Cancelled' || s.status === 'Expired' ? '' : `<button data-c="${s.id}">لغو</button>`}</td></tr>`).join('')
    || '<tr><td colspan="9" class="empty">اشتراکی ثبت نشده است</td></tr>';
}
$('#rows').onclick = async e => {
  const id = e.target.dataset.c; if (!id || !confirm('اشتراک لغو شود؟')) return;
  try { await api(`/subscriptions/${id}/cancel`, { method: 'POST' }); load(); } catch (er) { toast(errText(er), true); }
};
$('#d').onchange = () => $('#dp').textContent = $('#d').value ? faDate($('#d').value) : '';
$('#add').onclick = async () => {
  $('#fe').textContent = '';
  try {
    const [ms, ps] = await Promise.all([api('/members'), api('/plans')]);
    $('#m').innerHTML = ms.filter(x => x.isActive).map(x => `<option value="${x.id}">${esc(x.firstName + ' ' + x.lastName)} — ${esc(x.phoneNumber)}</option>`).join('');
    $('#p').innerHTML = ps.filter(x => x.isActive).map(x => `<option value="${x.id}">${esc(x.name)} (${x.durationDays} روز، ${money(x.price)})</option>`).join('');
    $('#dlg').showModal();
  } catch (e) { toast(errText(e), true); }
};
$('#cx').onclick = () => $('#dlg').close();
$('#f').onsubmit = async e => {
  e.preventDefault();
  try {
    await api('/subscriptions', { method: 'POST', body: { memberId: Number($('#m').value), planId: Number($('#p').value), startDate: $('#d').value || null } });
    $('#dlg').close(); toast('اشتراک ثبت شد'); load();
  } catch (er) { $('#fe').textContent = errText(er); }
};
load();
