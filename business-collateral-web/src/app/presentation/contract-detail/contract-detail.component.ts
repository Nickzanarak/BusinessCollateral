import { Component, inject, signal, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ContractService } from '../../domain/contract.service';
import { ContractDetail } from '../../models/contract.model';

@Component({
  selector: 'app-contract-detail',
  imports: [DatePipe, DecimalPipe],
  templateUrl: './contract-detail.component.html',
  styleUrl: './contract-detail.component.scss',
})
export class ContractDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private contractService = inject(ContractService);

  contract = signal<ContractDetail | null>(null);
  loading = signal<boolean>(true);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.contractService.getById(id).subscribe({
      next: (data) => {
        this.contract.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      },
    });
  }

  goBack() {
    this.router.navigate(['/dashboard']);
  }
}