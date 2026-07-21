import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../domain/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  // ถ้ามี token → แนบใส่ request ก่อนส่งออก
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
    return next(cloned);
  }

  // ไม่มี token → ส่ง request เดิมไปเฉยๆ (เช่นตอน login ที่ยังไม่มี token)
  return next(req);
};