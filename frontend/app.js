const API = "http://localhost:5000/api";

let klienciCache = [];
let kwiatyCache = [];
let zamowieniaCache = [];

function showTab(name) {
  document.querySelectorAll('.tab').forEach(t => t.style.display = 'none');
  document.getElementById(name).style.display = 'block';
}

async function request(url, options = {}) {
  const res = await fetch(url, options);
  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || `Błąd HTTP ${res.status}`);
  }
  if (res.status === 204) return null;
  return await res.json();
}

function money(value) {
  return Number(value || 0).toFixed(2) + ' zł';
}

function formatDate(value) {
  if (!value) return '';
  return new Date(value).toLocaleString('pl-PL');
}

function escapeText(value) {
  return String(value ?? '').replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));
}

// ---------- KLIENCI ----------
async function loadKlienci() {
  klienciCache = await request(`${API}/klienci`);
  const tbody = document.querySelector('#tabelaKlienci tbody');
  tbody.innerHTML = '';

  klienciCache.forEach(k => {
    tbody.innerHTML += `<tr>
      <td>${k.id}</td>
      <td>${escapeText(k.imie)}</td>
      <td>${escapeText(k.nazwisko)}</td>
      <td>${escapeText(k.email)}</td>
      <td>${escapeText(k.telefon)}</td>
      <td>
        <button class="edit" onclick='editKlient(${JSON.stringify(k)})'>Edytuj</button>
        <button class="delete" onclick="deleteKlient(${k.id})">Usuń</button>
      </td>
    </tr>`;
  });

  fillSelects();
}

function editKlient(k) {
  document.getElementById('klientId').value = k.id;
  document.getElementById('klientImie').value = k.imie;
  document.getElementById('klientNazwisko').value = k.nazwisko;
  document.getElementById('klientEmail').value = k.email;
  document.getElementById('klientTelefon').value = k.telefon;
  showTab('klienci');
}

function clearKlientForm() {
  document.getElementById('formKlient').reset();
  document.getElementById('klientId').value = '';
}

async function deleteKlient(id) {
  if (!confirm('Usunąć klienta?')) return;
  try {
    await request(`${API}/klienci/${id}`, { method: 'DELETE' });
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
}

document.getElementById('formKlient').addEventListener('submit', async e => {
  e.preventDefault();
  const id = document.getElementById('klientId').value;
  const klient = {
    id: id ? parseInt(id) : 0,
    imie: document.getElementById('klientImie').value,
    nazwisko: document.getElementById('klientNazwisko').value,
    email: document.getElementById('klientEmail').value,
    telefon: document.getElementById('klientTelefon').value
  };

  try {
    if (id) {
      await request(`${API}/klienci/${id}`, {
        method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(klient)
      });
    } else {
      await request(`${API}/klienci`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(klient)
      });
    }
    clearKlientForm();
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
});

// ---------- KWIATY ----------
async function loadKwiaty() {
  kwiatyCache = await request(`${API}/kwiaty`);
  const tbody = document.querySelector('#tabelaKwiaty tbody');
  tbody.innerHTML = '';

  kwiatyCache.forEach(k => {
    tbody.innerHTML += `<tr>
      <td>${k.id}</td>
      <td>${escapeText(k.nazwa)}</td>
      <td>${escapeText(k.kolor)}</td>
      <td>${money(k.cena)}</td>
      <td>${k.iloscNaStanie}</td>
      <td>${k.dostepny ? 'tak' : 'nie'}</td>
      <td>
        <button class="edit" onclick='editKwiat(${JSON.stringify(k)})'>Edytuj</button>
        <button class="delete" onclick="deleteKwiat(${k.id})">Usuń</button>
      </td>
    </tr>`;
  });

  fillSelects();
}

function editKwiat(k) {
  document.getElementById('kwiatId').value = k.id;
  document.getElementById('kwiatNazwa').value = k.nazwa;
  document.getElementById('kwiatKolor').value = k.kolor;
  document.getElementById('kwiatCena').value = k.cena;
  document.getElementById('kwiatIlosc').value = k.iloscNaStanie;
  showTab('kwiaty');
}

function clearKwiatForm() {
  document.getElementById('formKwiat').reset();
  document.getElementById('kwiatId').value = '';
}

async function deleteKwiat(id) {
  if (!confirm('Usunąć kwiat?')) return;
  try {
    await request(`${API}/kwiaty/${id}`, { method: 'DELETE' });
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
}

document.getElementById('formKwiat').addEventListener('submit', async e => {
  e.preventDefault();
  const id = document.getElementById('kwiatId').value;
  const kwiat = {
    id: id ? parseInt(id) : 0,
    nazwa: document.getElementById('kwiatNazwa').value,
    kolor: document.getElementById('kwiatKolor').value,
    cena: parseFloat(document.getElementById('kwiatCena').value),
    iloscNaStanie: parseInt(document.getElementById('kwiatIlosc').value),
    dostepny: parseInt(document.getElementById('kwiatIlosc').value) > 0
  };

  try {
    if (id) {
      await request(`${API}/kwiaty/${id}`, {
        method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(kwiat)
      });
    } else {
      await request(`${API}/kwiaty`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(kwiat)
      });
    }
    clearKwiatForm();
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
});

// ---------- ZAMÓWIENIA ----------
async function loadZamowienia() {
  zamowieniaCache = await request(`${API}/zamowienia`);
  const tbody = document.querySelector('#tabelaZamowienia tbody');
  tbody.innerHTML = '';

  zamowieniaCache.forEach(z => {
    tbody.innerHTML += `<tr>
      <td>${z.id}</td>
      <td>${formatDate(z.dataZamowienia)}</td>
      <td>${escapeText(z.klientNazwa)}</td>
      <td>${escapeText(z.kwiatNazwa)} (${escapeText(z.kwiatKolor)})</td>
      <td>${z.ilosc}</td>
      <td>${money(z.cenaBrutto)}</td>
      <td>${z.rabatProcent}%</td>
      <td>${money(z.cenaPoRabacie)}</td>
      <td><span class="status ${escapeText(z.status)}">${escapeText(z.status)}</span></td>
      <td>
        <button class="edit" onclick='editZamowienie(${JSON.stringify(z)})'>Edytuj</button>
        <button class="cancel" onclick="cancelZamowienie(${z.id})">Anuluj</button>
        <button class="delete" onclick="deleteZamowienie(${z.id})">Usuń</button>
      </td>
    </tr>`;
  });

  updateEmailLog();
}

function fillSelects() {
  const klientSelect = document.getElementById('zamowienieKlientId');
  const kwiatSelect = document.getElementById('zamowienieKwiatId');

  klientSelect.innerHTML = '<option value="">Wybierz klienta</option>';
  klienciCache.forEach(k => {
    klientSelect.innerHTML += `<option value="${k.id}">${escapeText(k.imie)} ${escapeText(k.nazwisko)}</option>`;
  });

  kwiatSelect.innerHTML = '<option value="">Wybierz kwiat</option>';
  kwiatyCache.forEach(k => {
    kwiatSelect.innerHTML += `<option value="${k.id}">${escapeText(k.nazwa)} - ${escapeText(k.kolor)} (${money(k.cena)}, stan: ${k.iloscNaStanie})</option>`;
  });
}

function editZamowienie(z) {
  document.getElementById('zamowienieId').value = z.id;
  document.getElementById('zamowienieKlientId').value = z.klientId;
  document.getElementById('zamowienieKwiatId').value = z.kwiatId;
  document.getElementById('zamowienieIlosc').value = z.ilosc;
  document.getElementById('zamowienieAdres').value = z.adresDostawy || '';
  document.getElementById('zamowienieStatus').value = z.status || 'nowe';
  showTab('zamowienia');
}

function clearZamowienieForm() {
  document.getElementById('formZamowienie').reset();
  document.getElementById('zamowienieId').value = '';
  document.getElementById('zamowienieIlosc').value = 1;
  document.getElementById('zamowienieStatus').value = 'nowe';
}

async function cancelZamowienie(id) {
  if (!confirm('Anulować zamówienie?')) return;
  try {
    await request(`${API}/zamowienia/${id}/anuluj`, { method: 'POST' });
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
}

async function deleteZamowienie(id) {
  if (!confirm('Usunąć zamówienie?')) return;
  try {
    await request(`${API}/zamowienia/${id}`, { method: 'DELETE' });
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
}

document.getElementById('formZamowienie').addEventListener('submit', async e => {
  e.preventDefault();
  const id = document.getElementById('zamowienieId').value;
  const zamowienie = {
    id: id ? parseInt(id) : 0,
    klientId: parseInt(document.getElementById('zamowienieKlientId').value),
    kwiatId: parseInt(document.getElementById('zamowienieKwiatId').value),
    ilosc: parseInt(document.getElementById('zamowienieIlosc').value),
    adresDostawy: document.getElementById('zamowienieAdres').value,
    status: document.getElementById('zamowienieStatus').value
  };

  try {
    if (id) {
      await request(`${API}/zamowienia/${id}`, {
        method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(zamowienie)
      });
    } else {
      await request(`${API}/zamowienia`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(zamowienie)
      });
    }
    clearZamowienieForm();
    await refreshAll();
  } catch (err) {
    alert(err.message);
  }
});

function updateEmailLog() {
  const emailLog = document.getElementById('emailLog');
  const messages = zamowieniaCache
    .filter(z => z.wiadomoscEmail)
    .map(z => `<div><strong>Zamówienie #${z.id}:</strong> ${escapeText(z.wiadomoscEmail)}</div>`);

  emailLog.innerHTML = messages.length ? messages.join('') : 'Brak wiadomości.';
}

async function refreshAll() {
  await loadKlienci();
  await loadKwiaty();
  await loadZamowienia();
}

showTab('klienci');
clearZamowienieForm();
refreshAll().catch(err => {
  alert('Nie udało się połączyć z API. Uruchom backend na http://localhost:5000. Szczegóły: ' + err.message);
});
