import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_ENDPOINTS } from '../configs/api.config';

export interface UserItem { id: number; fullName: string; }

@Injectable({ providedIn: 'root' })
export class UserService {
  constructor(private http: HttpClient) {}
  getAll(): Observable<UserItem[]> {
    return this.http.get<UserItem[]>(API_ENDPOINTS.user.getAll);
  }
}