layout('dashboard', 'داشبورد');
$('#main').insertAdjacentHTML('beforebegin', `<h1 class="gym-title">پنل مدیریتی باشگاه ${esc(localStorage.getItem('gf_gym') || '')}</h1>`);
const L = [['totalMembers', 'کل اعضا'], ['activeMembers', 'اعضای فعال'], ['activeTrainers', 'مربیان فعال'],
  ['activeSubscriptions', 'اشتراک‌های فعال'], ['expiringSoon', 'پایان تا ۷ روز آینده'], ['expiredSubscriptions', 'اشتراک‌های منقضی']];
api('/dashboard').then(d => {
  $('#main').innerHTML = `<div class="cards">${L.map(([k, l]) => `<div class="card"><b>${Number(d[k]).toLocaleString('fa-IR')}</b>${l}</div>`).join('')}</div>`;
}).catch(e => toast(errText(e), true));
