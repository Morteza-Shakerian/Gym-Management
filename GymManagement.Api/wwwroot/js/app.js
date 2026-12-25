const K = { a: 'gf_access', r: 'gf_refresh', u: 'gf_user', g: 'gf_gym' };
const $ = (s, r = document) => r.querySelector(s);
const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const faDate = v => {
  if (!v) return '—';
  const o = { dateStyle: 'medium' }; if (String(v).length === 10) o.timeZone = 'UTC';
  return new Intl.DateTimeFormat('fa-IR-u-ca-persian', o).format(new Date(v));
};
const faDateTime = v => v ? new Intl.DateTimeFormat('fa-IR-u-ca-persian', { dateStyle: 'short', timeStyle: 'medium' }).format(new Date(v)) : '—';
const money = v => Number(v).toLocaleString('fa-IR') + ' تومان';
const errText = e => [e.message, ...Object.values(e.errors || {}).flat()].join(' — ');

function saveAuth(d) {
  localStorage.setItem(K.a, d.accessToken); localStorage.setItem(K.r, d.refreshToken);
  localStorage.setItem(K.u, d.userName); localStorage.setItem(K.g, d.gymName);
}
// خروج واقعی: اول به سرور می‌گوییم رفرش‌توکن را باطل کند (تا کسی نتواند دوباره از آن استفاده کند)،
// بعد localStorage را پاک می‌کنیم. اگر سرور در دسترس نباشد هم باز از سیستم خارج می‌شویم (best-effort).
async function logout() {
  const rt = localStorage.getItem(K.r);
  if (rt) {
    try { await api('/auth/logout', { method: 'POST', body: { refreshToken: rt } }); }
    catch { /* حتی اگر ابطال سمت سرور شکست بخورد، کاربر را از فرانت خارج می‌کنیم */ }
  }
  Object.values(K).forEach(k => localStorage.removeItem(k));
  location.replace('login.html');
}
function requireAuth() { if (!localStorage.getItem(K.a)) location.replace('login.html'); }
function toast(m, bad) { const t = document.createElement('div'); t.className = 'toast' + (bad ? ' bad' : ''); t.textContent = m; document.body.append(t); setTimeout(() => t.remove(), 3500); }

let refreshing = null;
function doRefresh() {
  const rt = localStorage.getItem(K.r); if (!rt) return Promise.resolve(false);
  refreshing ??= fetch('/api/v1/auth/refresh', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ refreshToken: rt }) })
    .then(r => r.json()).then(j => { if (!j.success) return false; saveAuth(j.data); return true; })
    .catch(() => false).finally(() => { refreshing = null; });
  return refreshing;
}

async function api(path, { method = 'GET', body, auth = true } = {}, retry = true) {
  const h = { 'Content-Type': 'application/json' };
  const t = localStorage.getItem(K.a); if (auth && t) h.Authorization = 'Bearer ' + t;
  let res;
  try { res = await fetch('/api/v1' + path, { method, headers: h, body: body !== undefined ? JSON.stringify(body) : undefined }); }
  catch { throw new Error('ارتباط با سرور برقرار نشد'); }
  if (res.status === 401 && auth) {
    if (retry && await doRefresh()) return api(path, { method, body, auth }, false);
    logout(); throw new Error('نشست شما منقضی شد');
  }
  let j = null; try { j = await res.json(); } catch { }
  if (!j) throw new Error('پاسخ نامعتبر از سرور');
  if (!j.success) { const e = new Error(j.error?.message || 'خطا'); e.errors = j.error?.errors; throw e; }
  return j.data;
}

const NAV = [['dashboard', 'داشبورد'], ['members', 'اعضا'], ['trainers', 'مربیان'], ['plans', 'پلن‌ها'], ['subscriptions', 'اشتراک‌ها'], ['logs', 'لاگ‌ها']];
function layout(active, title) {
  requireAuth();
  const gym = esc(localStorage.getItem(K.g) || 'GymFlow');
  $('#app').innerHTML = `<aside><div class="brand">${gym}</div>${NAV.map(([k, l]) => `<a href="${k}.html" class="${k === active ? 'on' : ''}">${l}</a>`).join('')}</aside>
  <section><header><h2>${title}</h2><span>${esc(localStorage.getItem(K.u))}
    <button id="out" class="btn ghost">خروج</button>
    <button id="outAll" class="btn ghost" title="باطل‌کردن تمام Refresh Tokenهای فعال این حساب">خروج از همهٔ دستگاه‌ها</button>
  </span></header><main id="main"></main></section>`;
  $('#out').onclick = logout;
  $('#outAll').onclick = async () => {
    try { await api('/auth/logout-all', { method: 'POST' }); } catch { /* حتی اگر شکست بخورد خارج می‌شویم */ }
    Object.values(K).forEach(k => localStorage.removeItem(k));
    location.replace('login.html');
  };
}

// صفحهٔ CRUD عمومی برای اعضا، مربیان و پلن‌ها؛ از فیلدهای متنی/عددی و select (با بارگذاری پویای گزینه‌ها) پشتیبانی می‌کند
function crudPage(c) {
  $('#main').innerHTML = `<div class="bar"><input id="q" placeholder="جست‌وجو (نام یا موبایل)" ${c.search ? '' : 'hidden'}><button class="btn" id="add">+ افزودن</button></div>
  <table><thead><tr>${c.cols.map(x => `<th>${x.label}</th>`).join('')}<th></th></tr></thead><tbody id="rows"></tbody></table>
  <dialog id="dlg"><form id="f"><h3 id="dt"></h3>${c.fields.map(f => f.type === 'select'
    ? `<label>${f.label}<select name="${f.name}" required></select></label>`
    : `<label>${f.label}<input name="${f.name}" type="${f.type || 'text'}" ${f.attrs || ''} required></label>`).join('')}
  <p class="err" id="fe"></p><div class="row"><button class="btn">ذخیره</button><button type="button" class="btn ghost" id="cx">انصراف</button></div></form></dialog>`;
  let data = [], editing = null;
  const dlg = $('#dlg'), f = $('#f');
  async function load() {
    try { const q = c.search ? $('#q').value.trim() : ''; data = await api(c.endpoint + (q ? '?search=' + encodeURIComponent(q) : '')); draw(); }
    catch (e) { toast(errText(e), true); }
  }
  function draw() {
    $('#rows').innerHTML = data.map(r => `<tr>${c.cols.map(x => `<td>${x.fmt ? x.fmt(r[x.key], r) : esc(r[x.key])}</td>`).join('')}
      <td class="act"><button data-e="${r.id}">ویرایش</button><button data-t="${r.id}">${r.isActive ? 'غیرفعال‌سازی' : 'فعال‌سازی'}</button></td></tr>`).join('')
      || `<tr><td colspan="${c.cols.length + 1}" class="empty">موردی یافت نشد</td></tr>`;
  }
  async function open(r) {
    editing = r; $('#dt').textContent = r ? 'ویرایش' : 'افزودن'; $('#fe').textContent = '';
    for (const x of c.fields) {
      if (x.type === 'select') {
        const opts = await x.loadOptions();
        f.elements[x.name].innerHTML = opts.map(o => `<option value="${o.value}">${esc(o.label)}</option>`).join('');
      }
      f.elements[x.name].value = r ? r[x.name] : '';
    }
    dlg.showModal();
  }
  $('#add').onclick = () => open(null); $('#cx').onclick = () => dlg.close();
  if (c.search) { let t; $('#q').oninput = () => { clearTimeout(t); t = setTimeout(load, 300); }; }
  $('#rows').onclick = async e => {
    const b = e.target.closest('button'); if (!b) return;
    if (b.dataset.e) return open(data.find(x => x.id === Number(b.dataset.e)));
    if (b.dataset.t) {
      const r = data.find(x => x.id === Number(b.dataset.t));
      try { await api(`${c.endpoint}/${r.id}/active`, { method: 'PUT', body: { isActive: !r.isActive } }); load(); } catch (er) { toast(errText(er), true); }
    }
  };
  f.onsubmit = async e => {
    e.preventDefault();
    const body = {}; c.fields.forEach(x => body[x.name] = x.type === 'number' ? Number(f.elements[x.name].value)
      : x.type === 'select' ? Number(f.elements[x.name].value) : f.elements[x.name].value.trim());
    try {
      await api(editing ? `${c.endpoint}/${editing.id}` : c.endpoint, { method: editing ? 'PUT' : 'POST', body });
      dlg.close(); toast('ذخیره شد'); load();
    } catch (er) { $('#fe').textContent = errText(er); }
  };
  load();
}
