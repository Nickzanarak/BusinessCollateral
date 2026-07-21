import { environment } from '../../environments/environment';

const API_BASE = environment.apiUrl;

export const API_ENDPOINTS = {
  auth: {
    login: `${API_BASE}/api/auth/login`,
  },
  master: {
    branches: `${API_BASE}/api/master/branches`,
    prefixes: `${API_BASE}/api/master/prefixes`,
    personTypes: `${API_BASE}/api/master/person-types`,
    depositAccountTypes: `${API_BASE}/api/master/deposit-account-types`,
  },
  contract: {
    getAll: `${API_BASE}/api/contracts`,
    getById: (id: number) => `${API_BASE}/api/contracts/${id}`,
    create: `${API_BASE}/api/contracts`,
  },
  user: {
    getAll: `${API_BASE}/api/users`,
  },
};