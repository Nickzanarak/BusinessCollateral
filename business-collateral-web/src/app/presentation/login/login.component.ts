import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../domain/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  // เก็บข้อความ error ไว้โชว์ ถ้า login ไม่ผ่าน
  errorMessage = signal<string>('');

  // เก็บสถานะว่ากำลังส่งข้อมูลอยู่ไหม (กันกดปุ่มซ้ำ)
  isLoading = signal<boolean>(false);

  loginForm = this.fb.group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });

  onSubmit() {
    // ถ้าฟอร์มยังกรอกไม่ครบ ไม่ต้องทำอะไร
    if (this.loginForm.invalid) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    // ดึงค่าจากฟอร์ม
    const request = {
      username: this.loginForm.value.username!,
      password: this.loginForm.value.password!,
    };

    // เรียก AuthService ส่งไป backend
    this.authService.login(request).subscribe({
      next: () => {
        // login สำเร็จ  เด้งไปหน้า dashboard
        this.router.navigate(['/dashboard']);
      },
      error: () => {
        // login ไม่ผ่าน  โชว์ข้อความ error
        this.errorMessage.set('ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง');
        this.isLoading.set(false);
      },
    });
  }

  currentYear = new Date().getFullYear();
}