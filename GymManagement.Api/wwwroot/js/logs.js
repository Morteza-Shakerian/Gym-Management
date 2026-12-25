layout('logs', 'لاگ‌ها');
$('#main').innerHTML = `<div class="bar"><button class="btn" id="rf">بازخوانی</button></div>
<table><thead><tr><th>زمان</th><th>نوع</th><th>متد</th><th>مسیر</th><th>وضعیت</th><th>مدت (ms)</th><th>شناسه/پیام</th></tr></thead><tbody id="rows"></tbody></table>`;
async function load() {
  try {
    const d = await api('/logs?take=100');
    $('#rows').innerHTML = d.map(l => `<tr><td>${faDateTime(l.timestamp)}</td><td>${esc(l.kind)}</td><td>${esc(l.method)}</td><td>${esc(l.path)}</td>
    <td>${esc(l.status)}</td><td>${esc(l.durationMs)}</td><td title="${esc(l.message)}">${esc((l.message || l.correlationId || '').slice(0, 90))}</td></tr>`).join('')
      || '<tr><td colspan="7" class="empty">لاگی وجود ندارد</td></tr>';
  } catch (e) { toast(errText(e), true); }
}
$('#rf').onclick = load; load();
