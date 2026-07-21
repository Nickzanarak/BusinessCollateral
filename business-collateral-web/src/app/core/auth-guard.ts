import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../domain/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // ถ้า login แล้ว (มี token)  ให้เข้า
  if (authService.isLoggedIn()) {
    return true;
  }

  // ยังไม่ login เด้งกลับไปหน้า login
  router.navigate(['/login']);
  return false;
};