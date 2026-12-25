if (localStorage.getItem('gf_access')) location.replace('dashboard.html');
const show = reg => { $('#f').hidden = reg; $('#rf').hidden = !reg; };
$('#toReg').onclick = () => show(true);
$('#toLogin').onclick = () => show(false);
$('#f').onsubmit = async e => {
  e.preventDefault(); $('#fe').textContent = '';
  try {
    const d = await api('/auth/login', { method: 'POST', auth: false, body: { userName: $('#u').value.trim(), password: $('#p').value } });
    saveAuth(d); location.replace('dashboard.html');
  } catch (er) { $('#fe').textContent = errText(er); }
};
$('#rf').onsubmit = async e => {
  e.preventDefault(); $('#re').textContent = '';
  if ($('#rp').value !== $('#rp2').value) { $('#re').textContent = 'رمز عبور و تکرار آن یکسان نیست'; return; }
  try {
    await api('/auth/register', {
      method: 'POST', auth: false,
      body: {
        userName: $('#ru').value.trim(), password: $('#rp').value,
        gymName: $('#rgn').value.trim(), gymAddress: $('#rga').value.trim()
      }
    });
    // طبق خواستهٔ پروژه: بعد از ثبت‌نام وارد نمی‌شویم؛ به فرم ورود برمی‌گردیم
    $('#rf').reset(); show(false);
    $('#u').value = $('#ru').value;
    toast('ثبت‌نام با موفقیت انجام شد؛ اکنون وارد شوید');
  } catch (er) { $('#re').textContent = errText(er); }
};
