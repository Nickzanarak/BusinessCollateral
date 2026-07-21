import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_ENDPOINTS } from '../configs/api.config';
import { Branch } from '../models/master.model';

@Injectable({ providedIn: 'root' })
export class MasterService {
  constructor(private http: HttpClient) {}

  getBranches(): Observable<Branch[]> {
    return this.http.get<Branch[]>(API_ENDPOINTS.master.branches);
  }
  getPrefixes(): Observable<Branch[]> {
    return this.http.get<Branch[]>(API_ENDPOINTS.master.prefixes);
  }
  getPersonTypes(): Observable<Branch[]> {
    return this.http.get<Branch[]>(API_ENDPOINTS.master.personTypes);
  }
  getDepositAccountTypes(): Observable<Branch[]> {
    return this.http.get<Branch[]>(API_ENDPOINTS.master.depositAccountTypes);
  }
}