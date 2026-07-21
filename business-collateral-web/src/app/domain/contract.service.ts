import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_ENDPOINTS } from '../configs/api.config';
import { ContractList, ContractDetail } from '../models/contract.model';

@Injectable({ providedIn: 'root' })
export class ContractService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<ContractList[]> {
    return this.http.get<ContractList[]>(API_ENDPOINTS.contract.getAll);
  }

  getById(id: number): Observable<ContractDetail> {
    return this.http.get<ContractDetail>(API_ENDPOINTS.contract.getById(id));
  }

  create(payload: any) {
    return this.http.post<{ id: number }>(API_ENDPOINTS.contract.create, payload);
  }

  delete(id: number) {
    return this.http.delete(`${API_ENDPOINTS.contract.getAll}/${id}`);
  }
}