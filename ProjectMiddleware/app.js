// Frontend backend routing (using /route), station logic, polyline drawing
(function () {
    const BASE = 'http://localhost:8733/Design_Time_Addresses/ProjectMiddleware/Service1/rest';
    const ORS_KEY = 'YOUR_OPENROUTESERVICE_API_KEY'; // not shown in UI
    const SPEED_WALK = 1.3,
        SPEED_BIKE = 4.1; // fallback speeds m/s

    const $ = id => document.getElementById(id);

    function msg(t, type = 'info', timeout = 3000) {
        const host = $('msg');
        if (!host) return;
        host.innerHTML = `<div class="msg-box ${type === 'error' ? 'error' : type === 'success' ? 'success' : ''}">${t}</div>`;
        if (timeout > 0) setTimeout(() => {
            if (host.innerHTML.includes(t)) host.innerHTML = '';
        }, timeout);
    }

    function setText(id, text) {
        const el = $(id);
        if (el) el.textContent = text;
    }

    function tryParse(text) {
        if (!text || !text.trim()) return null;
        try {
            return JSON.parse(text);
        } catch {
            return null;
        }
    }

    async function getJson(url) {
        try {
            const r = await fetch(url, {
                headers: {
                    'Accept': 'application/json'
                }
            });
            if (!r.ok) return null;
            return tryParse(await r.text());
        } catch {
            return null;
        }
    }

    async function postJson(url, body) {
        try {
            const r = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                body: JSON.stringify(body)
            });
            if (!r.ok) return null;
            return tryParse(await r.text());
        } catch {
            return null;
        }
    }

    const enc = v => encodeURIComponent(v || '');
    const fetchPickup = (lat, lng, c) => getJson(`${BASE}/closestPickup?latitude=${lat}&longitude=${lng}&contract=${enc(c)}`);
    const fetchDrop = (lat, lng, c) => getJson(`${BASE}/closestDropoff?latitude=${lat}&longitude=${lng}&contract=${enc(c)}`);
    const fetchContracts = () => getJson(`${BASE}/stations`);

    // Map setup
    const map = L.map('map').setView([43.6044, 1.4442], 13);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '© OpenStreetMap'
    }).addTo(map);

    let originMarker = null,
        destMarker = null,
        activePoint = 'origin';
    let routeLayers = [];

    function clearRoute() {
        routeLayers.forEach(l => map.removeLayer(l));
        routeLayers = [];
    }

    function addPolyline(coords, color) {
        const line = L.polyline(coords, {
            color,
            weight: 4,
            opacity: 0.85
        });
        line.addTo(map);
        routeLayers.push(line);
    }

    async function reverseCity(lat, lng) {
        try {
            const r = await fetch(`https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${lat}&lon=${lng}`, {
                headers: {
                    'Accept': 'application/json',
                    'User-Agent': 'BikePlanner/1.0'
                }
            });
            if (!r.ok) return '';
            const j = tryParse(await r.text());
            const a = j && j.address || {};
            return (a.city || a.town || a.village || a.municipality || a.county || a.state || '').toLowerCase();
        } catch {
            return '';
        }
    }

    async function applyOrigin(lat, lng, silent) {
        $('latInput').value = lat.toFixed(6);
        $('lngInput').value = lng.toFixed(6);
        $('contractInput').value = await reverseCity(lat, lng);
        if (!silent) clearRoute();
    }

    async function applyDest(lat, lng, silent) {
        $('destLatInput').value = lat.toFixed(6);
        $('destLngInput').value = lng.toFixed(6);
        $('destContractInput').value = await reverseCity(lat, lng);
        if (!silent) clearRoute();
    }

    function setOrigin(lat, lng) {
        if (originMarker) originMarker.setLatLng([lat, lng]);
        else {
            originMarker = L.marker([lat, lng], {
                draggable: true,
                title: 'Origin'
            }).addTo(map);
            originMarker.on('dragend', () => {
                const p = originMarker.getLatLng();
                applyOrigin(p.lat, p.lng, true);
            });
        }
        applyOrigin(lat, lng);
    }

    function setDest(lat, lng) {
        if (destMarker) destMarker.setLatLng([lat, lng]);
        else {
            destMarker = L.marker([lat, lng], {
                draggable: true,
                title: 'Destination'
            }).addTo(map);
            destMarker.on('dragend', () => {
                const p = destMarker.getLatLng();
                applyDest(p.lat, p.lng, true);
            });
        }
        applyDest(lat, lng);
    }

    // expose for autocomplete integration
    window.setOriginFromAuto = (lat, lng) => {
        setOrigin(lat, lng);
        map.setView([lat, lng], 15);
        msg('Origin set', 'success');
    };
    window.setDestFromAuto = (lat, lng) => {
        setDest(lat, lng);
        map.setView([lat, lng], 15);
        msg('Destination set', 'success');
    };

    setOrigin(parseFloat($('latInput').value || '43.6044'), parseFloat($('lngInput').value || '1.4442'));
    setDest(parseFloat($('destLatInput').value || '43.6049'), parseFloat($('destLngInput').value || '1.4453'));

    Array.from(document.querySelectorAll('input[name="activePoint"]')).forEach(r => r.addEventListener('change', e => {
        activePoint = e.target.value;
        msg('Click map to set ' + activePoint, 'info', 1500);
    }));

    map.on('click', e => {
        const {
            lat,
            lng
        } = e.latlng;
        activePoint === 'origin' ? setOrigin(lat, lng) : setDest(lat, lng);
    });

    $('btnClearPoints').addEventListener('click', () => {
        if (originMarker) {
            map.removeLayer(originMarker);
            originMarker = null;
        }
        if (destMarker) {
            map.removeLayer(destMarker);
            destMarker = null;
        }
        clearRoute();
        msg('Points cleared', 'success');
    });

    function geo(btn, setter) {
        if (!navigator.geolocation) {
            msg('Geolocation unsupported', 'error');
            return;
        }
        btn.disabled = true;
        navigator.geolocation.getCurrentPosition(p => {
            setter(p.coords.latitude, p.coords.longitude);
            map.setView([p.coords.latitude, p.coords.longitude], 15);
            btn.disabled = false;
        }, e => {
            msg(e.message, 'error');
            btn.disabled = false;
        }, {
            enableHighAccuracy: true,
            timeout: 8000
        });
    }

    $('btnLocate').addEventListener('click', () => geo($('btnLocate'), setOrigin));
    $('btnLocateDest').addEventListener('click', () => geo($('btnLocateDest'), setDest));

    async function routeSegment(profile, fromLat, fromLng, toLat, toLng) {
        if ([fromLat, fromLng, toLat, toLng].some(v => Number.isNaN(v))) {
            console.warn('NaN coords in routeSegment', {
                profile,
                fromLat,
                fromLng,
                toLat,
                toLng
            });
            return {
                distance: 0,
                duration: 0,
                coords: [],
                fallback: true
            };
        }

        const body = {
            Profile: profile,
            FromLat: fromLat,
            FromLng: fromLng,
            ToLat: toLat,
            ToLng: toLng
        };

        let feature = await postJson(BASE + '/route', body);

        if (typeof feature === 'string') {
            try {
                feature = JSON.parse(feature);
            } catch (e) {
                console.error("Eroare la parsarea JSON-ului din C#", e);
                feature = null;
            }
        }

        if (feature && feature.error) {
            console.error("Eroare OpenRouteService:", feature.error);
            feature = null;
        }

        if (feature && feature.type === 'FeatureCollection' && feature.features && feature.features.length > 0) {
            const geoFeat = feature.features[0];

            const coordsRaw = (geoFeat.geometry && geoFeat.geometry.coordinates) || [];
            const latLng = coordsRaw.map(c => [c[1], c[0]]);

            const summary = (geoFeat.properties && geoFeat.properties.summary) || {};
            let dist = summary.distance;
            let dur = summary.duration;

            if (typeof dist !== 'number') dist = haversine(fromLat, fromLng, toLat, toLng);
            if (typeof dur !== 'number') dur = dist / (profile === 'foot-walking' ? SPEED_WALK : SPEED_BIKE);

            return {
                distance: dist,
                duration: dur,
                coords: latLng.length ? latLng : [
                    [fromLat, fromLng],
                    [toLat, toLng]
                ],
                fallback: false
            };
        }

        // api fallback - just a strght line
        const d = haversine(fromLat, fromLng, toLat, toLng);
        console.warn('Folosim linie dreapta (fallback)', {
            profile,
            dist: d
        });

        return {
            distance: d,
            duration: d / (profile === 'foot-walking' ? SPEED_WALK : SPEED_BIKE),
            coords: [
                [fromLat, fromLng],
                [toLat, toLng]
            ],
            fallback: true
        };
    }

    function haversine(lat1, lon1, lat2, lon2) {
        const R = 6371000,
            toRad = d => d * Math.PI / 180;
        const dLat = toRad(lat2 - lat1),
            dLon = toRad(lat2 - lon1);
        const a = Math.sin(dLat / 2) ** 2 + Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) * Math.sin(dLon / 2) ** 2;
        return 2 * R * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    }

    function fmtDist(m) {
        return (m / 1000).toFixed(2) + ' km';
    }

    function fmtDur(s) {
        return Math.round(s / 60) + ' min';
    }

    $('btnStations').addEventListener('click', async () => {
        const data = await fetchContracts();
        if (!data) {
            msg('Load failed', 'error');
            return;
        }
        const rows = $('rows');
        rows.innerHTML = '';
        data.forEach(c => {
            const tr = document.createElement('tr');
            tr.innerHTML = `<td>${c.name || ''}</td><td>${c.commercial_name || ''}</td><td>${c.country_code || ''}</td><td>${(c.cities || []).join(', ')}</td>`;
            rows.appendChild(tr);
        });
        msg('Contracts loaded', 'success');
    });

    $('closestForm').addEventListener('submit', async e => {
        e.preventDefault();
        const c = $('contractInput').value.trim();
        if (!c) {
            msg('No origin contract', 'error');
            return;
        }
        const st = await fetchPickup($('latInput').value, $('lngInput').value, c);
        $('closestOut').textContent = st ? JSON.stringify(st, null, 2) : '{}';
        msg(st ? 'Pickup found' : 'Pickup unavailable', st ? 'success' : 'error');
    });

    $('closestFormDest').addEventListener('submit', async e => {
        e.preventDefault();
        const c = $('destContractInput').value.trim();
        if (!c) {
            msg('No destination contract', 'error');
            return;
        }
        const st = await fetchDrop($('destLatInput').value, $('destLngInput').value, c);
        $('closestOutDest').textContent = st ? JSON.stringify(st, null, 2) : '{}';
        msg(st ? 'Dropoff found' : 'Dropoff unavailable', st ? 'success' : 'error');
    });

    $('btnFindBoth').addEventListener('click', async () => {
        const oc = $('contractInput').value.trim(),
            dc = $('destContractInput').value.trim();
        if (!oc || !dc) {
            msg('Contracts missing', 'error');
            return;
        }
        const [p, d] = await Promise.all([fetchPickup($('latInput').value, $('lngInput').value, oc), fetchDrop($('destLatInput').value, $('destLngInput').value, dc)]);
        $('closestOut').textContent = p ? JSON.stringify(p, null, 2) : '{}';
        $('closestOutDest').textContent = d ? JSON.stringify(d, null, 2) : '{}';
        msg(p && d ? 'Stations ok' : 'Missing station(s)', 'info');
    });

    $('btnCompareTimes').addEventListener('click', async () => {
        clearRoute();
        const oLat = parseFloat($('latInput').value),
            oLng = parseFloat($('lngInput').value),
            dLat = parseFloat($('destLatInput').value),
            dLng = parseFloat($('destLngInput').value);
        const oc = $('contractInput').value.trim(),
            dc = $('destContractInput').value.trim();
        const origin = {
            lat: oLat,
            lng: oLng
        },
            dest = {
                lat: dLat,
                lng: dLng
            };

        const walkDirect = await routeSegment('foot-walking', origin.lat, origin.lng, dest.lat, dest.lng);
        addPolyline(walkDirect.coords, '#6b7280');

        if (!oc && !dc) {
            setText('routeSummary', `Walk only\n${fmtDist(walkDirect.distance)} / ${fmtDur(walkDirect.duration)}`);
            msg('No contracts – walking only', 'error');
            return;
        }

        const pickupO = oc ? await fetchPickup(oLat, oLng, oc) : null;
        const dropO = oc ? await fetchDrop(dLat, dLng, oc) : null;
        const pickupD = dc ? await fetchPickup(oLat, oLng, dc) : null;
        const dropD = dc ? await fetchDrop(dLat, dLng, dc) : null;

        if (oc && dc && oc !== dc && pickupO && dropO && pickupD && dropD) {
            const w1 = await routeSegment('foot-walking', origin.lat, origin.lng, pickupO.position.lat, pickupO.position.lng);
            addPolyline(w1.coords, '#2e7d32');

            const b1 = await routeSegment('cycling-regular', pickupO.position.lat, pickupO.position.lng, dropO.position.lat, dropO.position.lng);
            addPolyline(b1.coords, '#1565c0');

            const wx = await routeSegment('foot-walking', dropO.position.lat, dropO.position.lng, pickupD.position.lat, pickupD.position.lng);
            addPolyline(wx.coords, '#2e7d32');

            const b2 = await routeSegment('cycling-regular', pickupD.position.lat, pickupD.position.lng, dropD.position.lat, dropD.position.lng);
            addPolyline(b2.coords, '#1565c0');

            const w2 = await routeSegment('foot-walking', dropD.position.lat, dropD.position.lng, dest.lat, dest.lng);
            addPolyline(w2.coords, '#2e7d32');

            const mixDist = w1.distance + b1.distance + wx.distance + b2.distance + w2.distance;
            const mixDur = w1.duration + b1.duration + wx.duration + b2.duration + w2.duration;

            setText('routeSummary', `Cross ${oc}→${dc}\nWalk only: ${fmtDist(walkDirect.distance)} / ${fmtDur(walkDirect.duration)}\nMix: ${fmtDist(mixDist)} / ${fmtDur(mixDur)}\n${mixDur < walkDirect.duration ? 'Faster: saves ' + fmtDur(walkDirect.duration - mixDur) : 'Faster: walk'}`);
            msg('Cross contract route computed', 'success');
            return;
        }

        const singlePickup = pickupO || pickupD;
        const singleDrop = dropO || dropD;
        const name = pickupO ? oc : dc;

        if (singlePickup && singleDrop) {
            const w1 = await routeSegment('foot-walking', origin.lat, origin.lng, singlePickup.position.lat, singlePickup.position.lng);
            addPolyline(w1.coords, '#2e7d32');

            const b = await routeSegment('cycling-regular', singlePickup.position.lat, singlePickup.position.lng, singleDrop.position.lat, singleDrop.position.lng);
            addPolyline(b.coords, '#1565c0');

            const w2 = await routeSegment('foot-walking', singleDrop.position.lat, singleDrop.position.lng, dest.lat, dest.lng);
            addPolyline(w2.coords, '#2e7d32');

            const mixDist = w1.distance + b.distance + w2.distance;
            const mixDur = w1.duration + b.duration + w2.duration;

            setText('routeSummary', `Single ${name}\nWalk only: ${fmtDist(walkDirect.distance)} / ${fmtDur(walkDirect.duration)}\nMix: ${fmtDist(mixDist)} / ${fmtDur(mixDur)}\n${mixDur < walkDirect.duration ? 'Faster: saves ' + fmtDur(walkDirect.duration - mixDur) : 'Faster: walk'}`);
            msg('Single contract route computed', 'success');
            return;
        }

        setText('routeSummary', `Walk only\n${fmtDist(walkDirect.distance)} / ${fmtDur(walkDirect.duration)}`);
        msg('Stations unavailable – walking only', 'error');
    });

    // Notifications (STOMP)
    let stompClient = null;
    let subs = [];
    const statusEl = $('notifStatus');
    const listEl = $('notifEvents');

    function severityClass(sev) {
        switch ((sev || '').toLowerCase()) {
            case 'green':
                return 'sev-green';
            case 'orange':
                return 'sev-orange';
            case 'red':
                return 'sev-red';
            default:
                return 'sev-unk';
        }
    }

    function addEvent(evt) {
        const li = document.createElement('li');
        li.className = severityClass(evt.severity) + ' notif-event';
        const payloadPreview = evt.payload ? JSON.stringify(evt.payload).slice(0, 80) + (JSON.stringify(evt.payload).length > 80 ? '…' : '') : '';
        li.innerHTML = `<div class="evt-row"><span class="sev-dot"></span><strong>${evt.type || 'EVENT'}</strong><span class="sev-tag">${(evt.severity || '').toUpperCase()}</span><span class="time">${(evt.timestampUtc || new Date().toISOString()).replace('T', ' ').replace('Z', '')}</span></div><div class="evt-body">${payloadPreview}</div>`;
        listEl.insertBefore(li, listEl.firstChild);
    }

    function currentTopics() {
        return Array.from(document.querySelectorAll('.topicChk:checked')).map(c => c.value);
    }

    function connectNotif() {
        if (stompClient) {
            msg('Already connected', 'info');
            return;
        }
        stompClient = new StompJs.Client({
            brokerURL: 'ws://localhost:61614/stomp',
            reconnectDelay: 5000
        });
        stompClient.onConnect = () => {
            msg('Notifications connected', 'success');
            statusEl.textContent = 'Connected';
            subs = currentTopics().map(t => stompClient.subscribe('/topic/' + t, m => {
                try {
                    addEvent(JSON.parse(m.body));
                } catch { }
            }));
            $('btnConnectNotif').disabled = true;
            $('btnDisconnectNotif').disabled = false;
        };
        stompClient.onStompError = (f) => {
            msg('STOMP error', 'error');
            console.error(f);
        };
        stompClient.onWebSocketError = (e) => {
            msg('WS error', 'error');
            console.error(e);
        };
        stompClient.activate();
    }

    function disconnectNotif() {
        if (!stompClient) {
            return;
        }
        subs.forEach(s => {
            try {
                s.unsubscribe();
            } catch { }
        });
        subs = [];
        stompClient.deactivate();
        stompClient = null;
        statusEl.textContent = 'Not connected';
        $('btnConnectNotif').disabled = false;
        $('btnDisconnectNotif').disabled = true;
        msg('Disconnected', 'info');
    }

    $('btnConnectNotif').addEventListener('click', connectNotif);
    $('btnDisconnectNotif').addEventListener('click', disconnectNotif);
    $('btnClearNotif').addEventListener('click', () => {
        listEl.innerHTML = '';
    });

    document.querySelectorAll('.topicChk').forEach(ch => ch.addEventListener('change', () => {
        if (!stompClient) return;
        subs.forEach(s => {
            try {
                s.unsubscribe();
            } catch { }
        });
        subs = currentTopics().map(t => stompClient.subscribe('/topic/' + t, m => {
            try {
                addEvent(JSON.parse(m.body));
            } catch { }
        }));
        msg('Topics updated', 'info', 1500);
    }));
})();

/*

sev-green   { color: #4caf50; }
sev-orange  { color: #ff9800; }
sev-red     { color: #f44336; }
sev-unk     { color: #9e9e9e; }

.notif-event { padding: 10px; margin: 5px 0; border-radius: 4px; }
.sev-dot { display: inline-block; width: 10px; height: 10px; border-radius: 50%; margin-right: 8px; vertical-align: middle; }
.evt-row { display: flex; align-items: center; justify-content: space-between; }
.evt-body { margin-top: 5px; font-size: 0.9em; color: #333; }
.time { font-size: 0.8em; color: #888; }

*/