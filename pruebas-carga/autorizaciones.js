import http from 'k6/http';
import { check, sleep } from 'k6';

const URL_BASE = __ENV.URL_BASE || __ENV.BASE_URL || 'http://api:8080';
const CONTRASENIA = __ENV.CONTRASENIA || 'Demo#2026';
const DURACION = __ENV.DURACION || '2m';
const VUS_LISTADO = parseInt(__ENV.VUS_LISTADO || '50');
const VUS_CREACION = parseInt(__ENV.VUS_CREACION || '10');

export const options = {
  scenarios: {
    listado: {
      executor: 'constant-vus',
      exec: 'listado',
      vus: VUS_LISTADO,
      duration: DURACION,
      tags: { grupo: 'listado' },
    },
    creacion: {
      executor: 'constant-vus',
      exec: 'creacion',
      vus: VUS_CREACION,
      duration: DURACION,
      tags: { grupo: 'creacion' },
    },
  },
  thresholds: {
    'http_req_duration{grupo:listado}': ['p(95)<300'],
    'http_req_failed': ['rate<0.01'],
    'checks': ['rate>0.99'],
    'http_req_duration{grupo:creacion}': ['max>=0'],
  },
};

function uuidv4() {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
    const r = Math.floor(Math.random() * 16);
    return (c === 'x' ? r : (r & 0x3) | 0x8).toString(16);
  });
}

const JSON_CABECERA = { 'Content-Type': 'application/json' };

function iniciarSesion(usuario) {
  const r = http.post(
    `${URL_BASE}/api/v1/autenticacion/iniciar-sesion`,
    JSON.stringify({ nombreUsuario: usuario, contrasenia: CONTRASENIA }),
    { headers: JSON_CABECERA, tags: { grupo: 'setup' } },
  );
  if (r.status !== 200) {
    throw new Error(`login ${usuario} fallo: ${r.status} ${r.body}`);
  }
  return r.json('datos.token');
}

function obtener(ruta, token) {
  const r = http.get(`${URL_BASE}${ruta}`, {
    headers: { Authorization: `Bearer ${token}` },
    tags: { grupo: 'setup' },
  });
  if (r.status !== 200) {
    throw new Error(`GET ${ruta} fallo: ${r.status} ${r.body}`);
  }
  return r.json('datos');
}

function aleatorio(lista) {
  return lista[Math.floor(Math.random() * lista.length)];
}

export function setup() {
  const tokenConsultor = iniciarSesion('consultor1');
  const tokenDigitador = iniciarSesion('digitador1');

  const afiliados = [];
  for (let p = 1; p <= 3; p++) {
    obtener(`/api/v1/afiliados?indicePagina=${p}&tamanioPagina=200`, tokenDigitador).elementos
      .filter((a) => a.activo)
      .forEach((a) => afiliados.push(a.id));
  }

  const intermediarios = obtener('/api/v1/intermediarios?tamanioPagina=200', tokenDigitador)
    .elementos.filter((i) => i.activo).map((i) => i.id);

  const tiposServicios = obtener('/api/v1/tipos-servicios', tokenDigitador);
  const tipoConsulta = tiposServicios.find((t) => t.codigo === 'CONSULTA');
  const servicios = obtener(`/api/v1/servicios?tamanioPagina=200&idTipoServicio=${tipoConsulta.id}`, tokenDigitador)
    .elementos.filter((s) => s.activo).map((s) => s.id);

  const prestadoresMedicos = [];
  const prestadoresFiltro = [];
  for (let p = 1; p <= 10 && prestadoresMedicos.length < 50; p++) {
    const pagina = obtener(`/api/v1/prestadores?indicePagina=${p}&tamanioPagina=200`, tokenDigitador).elementos;
    pagina.filter((x) => x.activo).forEach((x) => {
      prestadoresFiltro.push(x.id);
      if (x.codigoTipoPrestador === 'MEDICO') {
        prestadoresMedicos.push(x.id);
      }
    });
  }

  if (!afiliados.length || !intermediarios.length || !servicios.length || !prestadoresMedicos.length) {
    throw new Error('no se pudo armar el pool de datos validos');
  }

  return {
    tokenConsultor,
    tokenDigitador,
    afiliados,
    intermediarios,
    servicios,
    prestadoresMedicos,
    prestadoresFiltro,
  };
}

function armarFiltro(datos) {
  const tipo = Math.floor(Math.random() * 5);
  switch (tipo) {
    case 0:
      return '';
    case 1:
      return `idAfiliado=${aleatorio(datos.afiliados)}`;
    case 2: {
      const hasta = new Date(Date.now() - Math.random() * 365 * 24 * 3600 * 1000);
      const desde = new Date(hasta.getTime() - 30 * 24 * 3600 * 1000);
      return `fechaDesde=${desde.toISOString()}&fechaHasta=${hasta.toISOString()}`;
    }
    case 3:
      return `activo=${Math.random() < 0.9}`;
    default:
      return `idPrestador=${aleatorio(datos.prestadoresFiltro)}`;
  }
}

export function listado(datos) {
  const filtro = armarFiltro(datos);
  const paginas = 2 + Math.floor(Math.random() * 4);
  const cabeceras = { headers: { Authorization: `Bearer ${datos.tokenConsultor}` }, tags: { grupo: 'listado' } };
  let cursor = null;

  for (let i = 0; i < paginas; i++) {
    const partes = ['tamanioPagina=50'];
    if (filtro) partes.push(filtro);
    if (cursor) partes.push(`cursor=${encodeURIComponent(cursor)}`);
    const r = http.get(`${URL_BASE}/api/v1/autorizaciones?${partes.join('&')}`, cabeceras);
    const ok = check(r, { 'listado 200': (x) => x.status === 200 });
    if (!ok) break;
    const cuerpo = r.json('datos');
    const formaOk = check(cuerpo || {}, {
      'listado con elementos': (d) => d !== null && d !== undefined && Array.isArray(d.elementos),
      'listado respeta tamanioPagina': (d) => !!d && Array.isArray(d.elementos) && d.elementos.length <= 50,
    });
    if (!formaOk || !cuerpo || !cuerpo.tieneMas || !cuerpo.cursorSiguiente) break;
    cursor = cuerpo.cursorSiguiente;
    sleep(0.2);
  }
  sleep(0.5);
}

export function creacion(datos) {
  const cuerpo = {
    idAfiliado: aleatorio(datos.afiliados),
    idPrestador: aleatorio(datos.prestadoresMedicos),
    idIntermediario: aleatorio(datos.intermediarios),
    detalles: [
      { idServicio: aleatorio(datos.servicios), montoReclamado: Math.round((100 + Math.random() * 5000) * 100) / 100 },
    ],
  };
  const r = http.post(`${URL_BASE}/api/v1/autorizaciones`, JSON.stringify(cuerpo), {
    headers: { ...JSON_CABECERA, Authorization: `Bearer ${datos.tokenDigitador}`, 'Idempotency-Key': uuidv4() },
    tags: { grupo: 'creacion' },
  });
  check(r, {
    'creacion 201': (x) => x.status === 201,
    'creacion devuelve id': (x) => x.status === 201 && !!x.json('datos.id'),
  });
  sleep(1);
}
