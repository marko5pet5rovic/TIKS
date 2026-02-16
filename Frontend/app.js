const API_URL = 'http://localhost:5000/api';

function showNotification(message, type = 'success') {
    const notification = document.getElementById('notification');
    notification.textContent = message;
    notification.className = `notification ${type}`;
    notification.style.display = 'block';
    notification.style.opacity = '1';
    notification.style.visibility = 'visible';

    setTimeout(() => {
        notification.style.opacity = '0';
        notification.style.visibility = 'hidden';
        notification.style.display = 'none';
        notification.className = 'notification';
    }, 5000);
}

function formatDate(dateString) {
    if (!dateString) return '-';
    return dateString.split('T')[0];
}

function formatCurrency(amount) {
    return amount.toString();
}

// ZAPOSLENI 
async function loadZaposleni() {
    try {
        const response = await fetch(`${API_URL}/zaposleni`);
        const zaposleni = await response.json();

        const tbody = document.getElementById('zaposleni-tbody');
        const searchTerm = document.getElementById('zaposleni-search').value.toLowerCase();

        const filtered = zaposleni.filter(z =>
            z.ime?.toLowerCase().includes(searchTerm) ||
            z.prezime?.toLowerCase().includes(searchTerm) ||
            z.jmbg?.includes(searchTerm)
        );

        if (filtered.length === 0) {
            tbody.innerHTML = '<tr><td colspan="7" class="empty-state">Nema zaposlenih</td></tr>';
            return;
        }

        tbody.innerHTML = filtered.map(z => `
            <tr>
                <td>${z.jmbg}</td>
                <td>${z.ime}</td>
                <td>${z.prezime}</td>
                <td>${formatDate(z.datumRodjenja)}</td>
                <td>${z.brojTelefona || '-'}</td>
                <td>${z.email || '-'}</td>
                <td>
                    <div class="action-buttons">
                        <button class="btn-edit" onclick="editZaposleni('${z.jmbg}')">Izmeni</button>
                        <button class="btn-danger" onclick="deleteZaposleni('${z.jmbg}')">Obriši</button>
                    </div>
                </td>
            </tr>
        `).join('');
    } catch (error) {
        console.error('Error loading zaposleni:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}

document.getElementById('zaposleni-search').addEventListener('input', loadZaposleni);

// POZICIJE 
async function loadPozicije() {
    try {
        const response = await fetch(`${API_URL}/pozicija`);
        const pozicije = await response.json();
        const tbody = document.getElementById('pozicija-tbody');
        const searchTerm = document.getElementById('pozicija-search').value.toLowerCase();
        const zaposleniRes = await fetch(`${API_URL}/zaposleni`);
        const zaposleni = await zaposleniRes.json();

        const filtered = pozicije.filter(p => {
            const zap = zaposleni.find(z => z.jmbg === p.zaposleniJmbg);
            const zapIme = zap ? `${zap.ime} ${zap.prezime}`.toLowerCase() : '';
            return p.nazivPozicije?.toLowerCase().includes(searchTerm) ||
                zapIme.includes(searchTerm);
        });

        if (filtered.length === 0) {
            tbody.innerHTML = '<tr><td colspan="7" class="empty-state">Nema pozicija</td></tr>';
            return;
        }

        tbody.innerHTML = filtered.map(p => {
            const zap = zaposleni.find(z => z.jmbg === p.zaposleniJmbg);
            const isActive = !p.datumDo;

            return `
                <tr>
                    <td>${p.id}</td>
                    <td>${zap ? `${zap.ime} ${zap.prezime}` : p.zaposleniJmbg}</td>
                    <td>${p.nazivPozicije}</td>
                    <td>${formatDate(p.datumOd)}</td>
                    <td>${formatDate(p.datumDo)}</td>
                    <td><span class="status-badge ${isActive ? 'status-active' : 'status-inactive'}">${isActive ? 'Aktivna' : 'Neaktivna'}</span></td>
                    <td>
                        <div class="action-buttons">
                            <button class="btn-edit" onclick="editPozicija(${p.id})">Izmeni</button>
                            <button class="btn-danger" onclick="deletePozicija(${p.id})">Obriši</button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    } catch (error) {
        console.error('Error loading pozicije:', error);
    }
}

document.getElementById('pozicija-search').addEventListener('input', loadPozicije);

// PLATE 
async function loadPlate() {
    try {
        const response = await fetch(`${API_URL}/plata`);
        const plate = await response.json();

        const tbody = document.getElementById('plata-tbody');
        const searchTerm = document.getElementById('plata-search').value.toLowerCase();

        const zaposleniRes = await fetch(`${API_URL}/zaposleni`);
        const zaposleni = await zaposleniRes.json();

        const filtered = plate.filter(p => {
            const zap = zaposleni.find(z => z.jmbg === p.zaposleniJmbg);
            const zapIme = zap ? `${zap.ime} ${zap.prezime}`.toLowerCase() : '';
            return zapIme.includes(searchTerm);
        });

        if (filtered.length === 0) {
            tbody.innerHTML = '<tr><td colspan="5" class="empty-state">Nema plata</td></tr>';
            return;
        }

        tbody.innerHTML = filtered.map(p => {
            const zap = zaposleni.find(z => z.jmbg === p.zaposleniJmbg);
            return `
                <tr>
                    <td>${p.id}</td>
                    <td>${zap ? `${zap.ime} ${zap.prezime}` : p.zaposleniJmbg}</td>
                    <td>${formatCurrency(p.iznos)}</td>
                    <td>${formatDate(p.datumIsplate)}</td>
                    <td>
                        <div class="action-buttons">
                            <button class="btn-edit" onclick="editPlata(${p.id})">Izmeni</button>
                            <button class="btn-danger" onclick="deletePlata(${p.id})">Obriši</button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    } catch (error) {
        console.error('Error loading plate:', error);
    }
}

document.getElementById('plata-search').addEventListener('input', loadPlate);

// PROJEKTI 
async function loadProjekti() {
    try {
        const response = await fetch(`${API_URL}/projekat`);
        const projekti = await response.json();

        const tbody = document.getElementById('projekat-tbody');
        const searchTerm = document.getElementById('projekat-search').value.toLowerCase();

        const zaposleniRes = await fetch(`${API_URL}/zaposleni`);
        const zaposleni = await zaposleniRes.json();

        const filtered = projekti.filter(p => {
            const men = zaposleni.find(z => z.jmbg === p.menadzerJmbg);
            const menIme = men ? `${men.ime} ${men.prezime}`.toLowerCase() : '';
            return menIme.includes(searchTerm);
        });

        if (filtered.length === 0) {
            tbody.innerHTML = '<tr><td colspan="6" class="empty-state">Nema projekata</td></tr>';
            return;
        }

        tbody.innerHTML = filtered.map(p => {
            const men = zaposleni.find(z => z.jmbg === p.menadzerJmbg);
            const isActive = !p.datumDo;

            return `
                <tr>
                    <td>${p.id}</td>
                    <td>${men ? `${men.ime} ${men.prezime}` : p.menadzerJmbg}</td>
                    <td>${formatDate(p.datumOd)}</td>
                    <td>${formatDate(p.datumDo)}</td>
                    <td><span class="status-badge ${isActive ? 'status-active' : 'status-inactive'}">${isActive ? 'Aktivan' : 'Završen'}</span></td>
                    <td>
                        <div class="action-buttons">
                            <button class="btn-edit" onclick="editProjekat(${p.id})">Izmeni</button>
                            <button class="btn-danger" onclick="deleteProjekat(${p.id})">Obriši</button>
                        </div>
                    </td>
                </tr>
            `;
        }).join('');
    } catch (error) {
        console.error('Error loading projekti:', error);
    }
}

document.getElementById('projekat-search').addEventListener('input', loadProjekti);

async function loadRadioNa() {
    console.log('loadRadioNa - START');
    try {
        const response = await fetch(`${API_URL}/radioNa`);
        let radioNaList = await response.json();

        if (radioNaList.radioNa) {
            radioNaList = radioNaList.radioNa;
        }

        const searchTerm = document.getElementById('radioNa-search').value.toLowerCase();
        const uniqueList = [];
        const seenIds = new Set();
        radioNaList.forEach(item => {
            if (!seenIds.has(item.id)) {
                seenIds.add(item.id);
                uniqueList.push(item);
            }
        });

        for (let item of uniqueList) {
            try {
                const pozicijaRes = await fetch(`${API_URL}/pozicija/${item.pozicijaId}`);
                const pozicija = await pozicijaRes.json();

                if (pozicija.zaposleniJmbg) {
                    const zaposleniRes = await fetch(`${API_URL}/zaposleni/${pozicija.zaposleniJmbg}`);
                    const zaposleni = await zaposleniRes.json();
                    item.zaposleniIme = zaposleni.ime;
                } else {
                    item.zaposleniIme = 'N/A';
                }

                const projekatRes = await fetch(`${API_URL}/projekat/${item.projekatId}`);
                const projekat = await projekatRes.json();
                item.projekatNaziv = projekat.menadzer || `Projekat ${item.projekatId}`;
                item.pozicijaNaziv = pozicija.naziv || `Pozicija ${item.pozicijaId}`;

            } catch (err) {
                console.error(`Greška za item ${item.id}:`, err);
                item.zaposleniIme = 'N/A';
            }
        }

        const filteredList = uniqueList.filter(item => {
            return (item.opis || '').toLowerCase().includes(searchTerm) ||
                (item.zaposleniIme || '').toLowerCase().includes(searchTerm) ||
                (item.projekatNaziv || '').toLowerCase().includes(searchTerm);
        });

        const tbody = document.getElementById('radioNa-tbody');
        tbody.innerHTML = '';

        filteredList.sort((a, b) => a.id - b.id);

        filteredList.forEach(item => {
            const row = document.createElement('tr');
            row.setAttribute('data-id', item.id);
            row.innerHTML = `
                <td>${item.id}</td>
                <td>${item.projekatNaziv || `Projekat ${item.projekatId}`}</td>
                <td>${item.pozicijaNaziv || `Pozicija ${item.pozicijaId}`}</td>
                <td>${item.zaposleniIme || 'N/A'}</td>
                <td>${item.opis || ''}</td>
                <td>
                    <button class="btn-edit" onclick="editRadioNa(${item.id})">Izmeni</button>
                    <button class="btn-danger" onclick="deleteRadioNa(${item.id})">Obriši</button>
                </td>
            `;
            tbody.appendChild(row);
        });

    } catch (error) {
        console.error('Error:', error);
    }
}

document.getElementById('radioNa-search').addEventListener('input', loadRadioNa);

// POPULATE DROPDOWNS 
async function populateZaposleniDropdown(entity) {
    const selectId = entity === 'projekat' ? `${entity}-menadzer` : `${entity}-zaposleni`;
    const select = document.getElementById(selectId);
    if (!select) return;

    try {
        const response = await fetch(`${API_URL}/zaposleni`);
        const zaposleni = await response.json();

        select.innerHTML = '<option value="">-- Izaberite zaposlenog --</option>';
        zaposleni.forEach(z => {
            const option = document.createElement('option');
            option.value = z.jmbg;
            option.textContent = `${z.ime} ${z.prezime} (${z.jmbg})`;
            select.appendChild(option);
        });
    } catch (error) {
        console.error('Error populating dropdown:', error);
    }
}

// TAB NAVIGACIJA 
document.addEventListener('DOMContentLoaded', function () {
    const tabs = document.querySelectorAll('.tab-btn');
    const sections = document.querySelectorAll('.entity-section');
    const radioNaSearch = document.getElementById('radioNa-search');
    if (radioNaSearch) {
        radioNaSearch.addEventListener('input', function (e) {
            filterRadioNaTable(e.target.value.toLowerCase());
        });
        console.log('Search listener dodat za Radio Na');
    }
    tabs.forEach(tab => {
        tab.addEventListener('click', function () {
            tabs.forEach(t => t.classList.remove('active'));
            sections.forEach(s => s.classList.remove('active'));

            this.classList.add('active');
            const entity = this.dataset.entity;
            document.getElementById(`${entity}-section`).classList.add('active');

            switch (entity) {
                case 'zaposleni': loadZaposleni(); break;
                case 'pozicija': loadPozicije(); break;
                case 'plata': loadPlate(); break;
                case 'projekat': loadProjekti(); break;
                case 'radioNa': loadRadioNa(); break;
            }
        });
    });
    loadZaposleni();
});

// PLACEHOLDER ZA OSTALE FUNKCIJE 
async function showAddForm(entity) {
    document.querySelectorAll('.form-container')
        .forEach(f => f.style.display = 'none');

    document.querySelectorAll('.entity-section')
        .forEach(section => section.classList.remove('active'));

    document.querySelectorAll('.tab-btn')
        .forEach(btn => btn.classList.remove('active'));

    const section = document.getElementById(`${entity}-section`);
    if (section) section.classList.add('active');

    const tabBtn = document.querySelector(`[data-entity="${entity}"]`);
    if (tabBtn) tabBtn.classList.add('active');

    const formElement = document.getElementById(`${entity}-form-element`);
    if (formElement) formElement.reset();

    document.getElementById(`${entity}-edit-mode`).value = 'false';

    const title = document.getElementById(`${entity}-form-title`);
    if (title) title.textContent = `Dodaj ${getEntityDisplayName(entity)}`;

    const form = document.getElementById(`${entity}-form`);
    if (form) form.style.display = 'block';

    if (entity === 'pozicija' || entity === 'plata' || entity === 'projekat') {
        await populateZaposleniDropdown(entity);
    }

    if (entity === 'radioNa') {
        await populateProjektiDropdown();
        await populatePozicijeDropdown();
    }
}


function hideForm(entity) {
    const form = document.getElementById(`${entity}-form`);
    if (form) form.style.display = 'none';
}


function getEntityDisplayName(entity) {
    const names = {
        'zaposleni': 'Novog Zaposlenog',
        'pozicija': 'Novu Poziciju',
        'plata': 'Novu Platu',
        'projekat': 'Novi Projekat',
        'radioNa': 'Novu Vezu'
    };
    return names[entity] || '';
}

// ZAPOSLENI - EDIT 
async function editZaposleni(jmbg) {
    try {
        const response = await fetch(`${API_URL}/zaposleni/${jmbg}`);
        const zaposleni = await response.json();

        document.getElementById('zaposleni-edit-mode').value = 'true';
        document.getElementById('zaposleni-original-jmbg').value = jmbg;
        document.getElementById('zaposleni-jmbg').value = zaposleni.jmbg;
        document.getElementById('zaposleni-jmbg').readOnly = true;
        document.getElementById('zaposleni-ime').value = zaposleni.ime;
        document.getElementById('zaposleni-prezime').value = zaposleni.prezime;
        document.getElementById('zaposleni-datum-rodjenja').value = zaposleni.datumRodjenja.split('T')[0];
        document.getElementById('zaposleni-telefon').value = zaposleni.brojTelefona || '';
        document.getElementById('zaposleni-email').value = zaposleni.email || '';

        document.getElementById('zaposleni-form-title').textContent = 'Izmeni Zaposlenog';
        document.getElementById('zaposleni-form').style.display = 'block';
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}

// ZAPOSLENI - DELETE 
function deleteZaposleni(jmbg) {
    showConfirmModal(`Da li ste sigurni da želite da obrišete zaposlenog sa JMBG: ${jmbg}?`, async () => {
        try {
            const response = await fetch(`${API_URL}/zaposleni/${jmbg}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                showNotification('Zaposleni uspešno obrisan!');
                loadZaposleni();
            } else {
                const error = await response.text();
                showNotification(error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Greška pri brisanju', 'error');
        }
    });
}

// POZICIJA - EDIT 
async function editPozicija(id) {
    try {
        const response = await fetch(`${API_URL}/pozicija/${id}`);
        const pozicija = await response.json();

        document.getElementById('pozicija-edit-mode').value = 'true';
        document.getElementById('pozicija-id').value = pozicija.id;

        await populateZaposleniDropdown('pozicija');
        document.getElementById('pozicija-zaposleni').value = pozicija.zaposleniJmbg;
        document.getElementById('pozicija-naziv').value = pozicija.nazivPozicije;
        document.getElementById('pozicija-datum-od').value = pozicija.datumOd.split('T')[0];
        document.getElementById('pozicija-datum-do').value = pozicija.datumDo ? pozicija.datumDo.split('T')[0] : '';

        document.getElementById('pozicija-form-title').textContent = 'Izmeni Poziciju';
        document.getElementById('pozicija-form').style.display = 'block';
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}

// POZICIJA - DELETE 
function deletePozicija(id) {
    showConfirmModal(`Da li ste sigurni da želite da obrišete poziciju #${id}?`, async () => {
        try {
            const response = await fetch(`${API_URL}/pozicija/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                showNotification('Pozicija uspešno obrisana!');
                loadPozicije();
            } else {
                const error = await response.text();
                showNotification(error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Greška pri brisanju', 'error');
        }
    });
}

// PLATA - EDIT 
async function editPlata(id) {
    try {
        const response = await fetch(`${API_URL}/plata/${id}`);
        const plata = await response.json();

        document.getElementById('plata-edit-mode').value = 'true';
        document.getElementById('plata-id').value = plata.id;

        await populateZaposleniDropdown('plata');
        document.getElementById('plata-zaposleni').value = plata.zaposleniJmbg;
        document.getElementById('plata-iznos').value = plata.iznos;
        document.getElementById('plata-datum-isplate').value = plata.datumIsplate.split('T')[0];

        document.getElementById('plata-form-title').textContent = 'Izmeni Platu';
        document.getElementById('plata-form').style.display = 'block';
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}

// PLATA - DELETE 
function deletePlata(id) {
    showConfirmModal(`Da li ste sigurni da želite da obrišete platu #${id}?`, async () => {
        try {
            const response = await fetch(`${API_URL}/plata/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                showNotification('Plata uspešno obrisana!');
                loadPlate();
            } else {
                const error = await response.text();
                showNotification(error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Greška pri brisanju', 'error');
        }
    });
}

// PROJEKAT - EDIT 
async function editProjekat(id) {
    try {
        const response = await fetch(`${API_URL}/projekat/${id}`);
        const projekat = await response.json();

        document.getElementById('projekat-edit-mode').value = 'true';
        document.getElementById('projekat-id').value = projekat.id;

        await populateZaposleniDropdown('projekat');
        document.getElementById('projekat-menadzer').value = projekat.menadzerJmbg;
        document.getElementById('projekat-datum-od').value = projekat.datumOd.split('T')[0];
        document.getElementById('projekat-datum-do').value = projekat.datumDo ? projekat.datumDo.split('T')[0] : '';

        document.getElementById('projekat-form-title').textContent = 'Izmeni Projekat';
        document.getElementById('projekat-form').style.display = 'block';
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}

// PROJEKAT - DELETE 
function deleteProjekat(id) {
    showConfirmModal(`Da li ste sigurni da želite da obrišete projekat #${id}?`, async () => {
        try {
            const response = await fetch(`${API_URL}/projekat/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                showNotification('Projekat uspešno obrisan!');
                loadProjekti();
            } else {
                const error = await response.text();
                showNotification(error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Greška pri brisanju', 'error');
        }
    });
}

// RADIO NA - SAVE FUNCTION 
async function saveRadioNa(event) {
    event.preventDefault();

    const isEditMode = document.getElementById('radioNa-edit-mode').value === 'true';
    const id = document.getElementById('radioNa-id').value;

    const radioNaData = {
        projekatId: parseInt(document.getElementById('radioNa-projekat').value),
        pozicijaId: parseInt(document.getElementById('radioNa-pozicija').value),
        opis: document.getElementById('radioNa-opis').value || null
    };

    if (isEditMode) {
        radioNaData.id = parseInt(id);
    }
    const requestBody = radioNaData;

    try {
        let url = `${API_URL}/radioNa`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/radioNa/${id}`;
            method = 'PUT';
        }

        console.log('Šaljem:', requestBody);

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(requestBody)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Uspešno izmenjeno!' : 'Uspešno dodato!');
            hideForm('radioNa');
            await loadRadioNa();
        } else {
            const errorText = await response.text();
            console.error('Greška:', errorText);
            showNotification(`Greška ${response.status}`, 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju', 'error');
    }
}
// RADIO NA - EDIT 
async function editRadioNa(id) {
    try {
        const response = await fetch(`${API_URL}/radioNa/${id}`);
        const radioNa = await response.json();

        console.log('RadioNa data:', radioNa);

        document.getElementById('radioNa-edit-mode').value = 'true';
        document.getElementById('radioNa-id').value = radioNa.id;

        await populateProjektiDropdown();
        await populatePozicijeDropdown();

        document.getElementById('radioNa-projekat').value = radioNa.projekatId;
        document.getElementById('radioNa-pozicija').value = radioNa.pozicijaId;
        document.getElementById('radioNa-opis').value = radioNa.opis || '';

        document.getElementById('radioNa-form-title').textContent = 'Izmeni Radio Na';
        document.getElementById('radioNa-form').style.display = 'block';

    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri učitavanju podataka', 'error');
    }
}


// RADIO NA - DELETE 
function deleteRadioNa(id) {
    showConfirmModal(`Da li ste sigurni da želite da obrišete Radio Na #${id}?`, async () => {
        try {
            const response = await fetch(`${API_URL}/radioNa/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                showNotification('Radio Na uspešno obrisano!');
                loadRadioNa();
            } else {
                const error = await response.text();
                showNotification(error, 'error');
            }
        } catch (error) {
            console.error('Error:', error);
            showNotification('Greška pri brisanju', 'error');
        }
    });
}

// POPULATE PROJEKTI DROPDOWN 
async function populateProjektiDropdown() {
    const response = await fetch(`${API_URL}/projekat`);
    const projekti = await response.json();

    const select = document.getElementById('radioNa-projekat');
    select.innerHTML = '<option value="">Izaberi projekat</option>';

    projekti.forEach(p => {
        const option = document.createElement('option');
        option.value = p.id;
        option.textContent = `Projekat #${p.id}`;
        select.appendChild(option);
    });
}


// POPULATE POZICIJE DROPDOWN 
async function populatePozicijeDropdown() {
    const response = await fetch(`${API_URL}/pozicija`);
    const pozicije = await response.json();
    const select = document.getElementById('radioNa-pozicija');
    select.innerHTML = '<option value="">Izaberi poziciju</option>';

    pozicije.forEach(p => {
        const option = document.createElement('option');
        option.value = p.id;
        option.textContent = p.nazivPozicije;
        select.appendChild(option);
    });
}


function showConfirmModal(message, onConfirm) {
    const modal = document.getElementById("confirm-modal");
    const overlay = document.querySelector(".modal-overlay");

    modal.classList.add("show");
    overlay.classList.add("show");

    modal.style.display = "block";
    overlay.style.display = "block";

    document.getElementById("confirm-message").textContent = message;

    window.confirmAction = onConfirm;
}


function closeModal() {
    const modal = document.getElementById("confirm-modal");
    const overlay = document.querySelector(".modal-overlay");

    modal.classList.remove("show");
    overlay.classList.remove("show");

    modal.style.display = "none";
    overlay.style.display = "none";
}

// ZAPOSLENI - FORM SUBMIT 
document.getElementById('zaposleni-form-element').addEventListener('submit', async function (e) {
    e.preventDefault();

    const isEditMode = document.getElementById('zaposleni-edit-mode').value === 'true';
    const originalJmbg = document.getElementById('zaposleni-original-jmbg').value;

    const zaposleniData = {
        jmbg: document.getElementById('zaposleni-jmbg').value,
        ime: document.getElementById('zaposleni-ime').value,
        prezime: document.getElementById('zaposleni-prezime').value,
        datumRodjenja: document.getElementById('zaposleni-datum-rodjenja').value,
        brojTelefona: document.getElementById('zaposleni-telefon').value,
        email: document.getElementById('zaposleni-email').value
    };

    try {
        let url = `${API_URL}/zaposleni`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/zaposleni/${originalJmbg}`;
            method = 'PUT';
        }

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(zaposleniData)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Zaposleni uspešno izmenjen!' : 'Zaposleni uspešno dodat!');
            hideForm('zaposleni');
            loadZaposleni();
            document.getElementById('zaposleni-jmbg').readOnly = false;
        } else {
            const error = await response.text();
            showNotification(error, 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju podataka', 'error');
    }
});

// POZICIJA - FORM SUBMIT 
document.getElementById('pozicija-form-element').addEventListener('submit', async function (e) {
    e.preventDefault();

    const isEditMode = document.getElementById('pozicija-edit-mode').value === 'true';
    const id = document.getElementById('pozicija-id').value;

    const pozicijaData = {
        id: isEditMode ? parseInt(id) : 0,
        zaposleniJmbg: document.getElementById('pozicija-zaposleni').value,
        nazivPozicije: document.getElementById('pozicija-naziv').value,
        datumOd: document.getElementById('pozicija-datum-od').value,
        datumDo: document.getElementById('pozicija-datum-do').value || null
    };

    try {
        let url = `${API_URL}/pozicija`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/pozicija/${id}`;
            method = 'PUT';
        }

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(pozicijaData)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Pozicija uspešno izmenjena!' : 'Pozicija uspešno dodata!');
            hideForm('pozicija');
            loadPozicije();
        } else {
            const error = await response.text();
            showNotification(error, 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju podataka', 'error');
    }
});

// PLATA - FORM SUBMIT 
document.getElementById('plata-form-element').addEventListener('submit', async function (e) {
    e.preventDefault();

    const isEditMode = document.getElementById('plata-edit-mode').value === 'true';
    const id = document.getElementById('plata-id').value;

    const plataData = {
        id: isEditMode ? parseInt(id) : 0,
        zaposleniJmbg: document.getElementById('plata-zaposleni').value,
        iznos: parseFloat(document.getElementById('plata-iznos').value),
        datumIsplate: document.getElementById('plata-datum-isplate').value
    };

    try {
        let url = `${API_URL}/plata`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/plata/${id}`;
            method = 'PUT';
        }

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(plataData)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Plata uspešno izmenjena!' : 'Plata uspešno dodata!');
            hideForm('plata');
            loadPlate();
        } else {
            const error = await response.text();
            showNotification(error, 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju podataka', 'error');
    }
});

// PROJEKAT - FORM SUBMIT 
document.getElementById('projekat-form-element').addEventListener('submit', async function (e) {
    e.preventDefault();

    const isEditMode = document.getElementById('projekat-edit-mode').value === 'true';
    const id = document.getElementById('projekat-id').value;

    const projekatData = {
        id: isEditMode ? parseInt(id) : 0,
        menadzerJmbg: document.getElementById('projekat-menadzer').value,
        datumOd: document.getElementById('projekat-datum-od').value,
        datumDo: document.getElementById('projekat-datum-do').value || null
    };

    try {
        let url = `${API_URL}/projekat`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/projekat/${id}`;
            method = 'PUT';
        }

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(projekatData)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Projekat uspešno izmenjen!' : 'Projekat uspešno dodat!');
            hideForm('projekat');
            loadProjekti();
        } else {
            const error = await response.text();
            showNotification(error, 'error');
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju podataka', 'error');
    }
});

document.getElementById("confirm-delete-btn").addEventListener("click", function () {
    if (typeof window.confirmAction === "function") {
        window.confirmAction();
    }
    closeModal();
});

// RADIO NA - FORM SUBMIT
document.getElementById('radioNa-form-element').addEventListener('submit', async function (e) {
    e.preventDefault();

    const isEditMode = document.getElementById('radioNa-edit-mode').value === 'true';
    const id = document.getElementById('radioNa-id').value;

    const radioNaData = {
        projekatId: parseInt(document.getElementById('radioNa-projekat').value),
        pozicijaId: parseInt(document.getElementById('radioNa-pozicija').value),
        opis: document.getElementById('radioNa-opis').value || null
    };

    if (isEditMode) {
        radioNaData.id = parseInt(id);
    }

    const requestBody = radioNaData


    try {
        let url = `${API_URL}/radioNa`;
        let method = 'POST';

        if (isEditMode) {
            url = `${API_URL}/radioNa/${id}`;
            method = 'PUT';
        }

        console.log('Sending request:', requestBody);

        const response = await fetch(url, {
            method: method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(requestBody)
        });

        if (response.ok) {
            showNotification(isEditMode ? 'Veza uspešno izmenjena!' : 'Veza uspešno dodata!');
            hideForm('radioNa');
            await loadRadioNa();
        } else {
            const errorText = await response.text();
            console.error('API Error Response:', errorText);
            try {
                const errorJson = JSON.parse(errorText);
                showNotification('Greška: ' + JSON.stringify(errorJson.errors || errorJson), 'error');
            } catch {
                showNotification('Greška pri čuvanju podataka: ' + errorText, 'error');
            }
        }
    } catch (error) {
        console.error('Error:', error);
        showNotification('Greška pri čuvanju podataka', 'error');
    }
});
