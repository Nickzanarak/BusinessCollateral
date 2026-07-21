import { Component, inject, signal, computed, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ContractService } from '../../domain/contract.service';
import { AuthService } from '../../domain/auth.service';
import { ContractList } from '../../models/contract.model';

@Component({
  selector: 'app-dashboard',
  imports: [DatePipe, FormsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private contractService = inject(ContractService);
  private authService = inject(AuthService);
  private router = inject(Router);

  contracts = signal<ContractList[]>([]);
  currentUser = this.authService.currentUser;

  // คำค้นหา
  searchText = signal<string>('');

  // รายการที่กรองแล้ว — คำนวณอัตโนมัติเมื่อ contracts หรือ searchText เปลี่ยน
  filteredContracts = computed(() => {
    const keyword = this.searchText().trim().toLowerCase();
    if (!keyword) return this.contracts();

    return this.contracts().filter((c) =>
      c.id.toString().includes(keyword) ||
      (c.debtorName ?? '').toLowerCase().includes(keyword)
    );
  });

  ngOnInit() {
    this.contractService.getAll().subscribe({
      next: (data) => this.contracts.set(data),
      error: () => console.log('ดึงรายการสัญญาไม่สำเร็จ'),
    });
  }

  goToCreate() {
    this.router.navigate(['/contracts/create']);
  }

  goToDetail(id: number) {
    this.router.navigate(['/contracts', id]);
  }

  onDelete(id: number) {
    if (!confirm(`ต้องการลบสัญญา #${id} ใช่หรือไม่?`)) return;

    this.contractService.delete(id).subscribe({
      next: () => {
        // ลบออกจากตารางทันที (ไม่ต้องโหลดใหม่)
        this.contracts.set(this.contracts().filter((c) => c.id !== id));
      },
      error: () => alert('ลบไม่สำเร็จ'),
    });
  }

  onLogout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  
}