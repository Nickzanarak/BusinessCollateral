import { Routes } from '@angular/router';
import { LoginComponent } from './presentation/login/login.component';
import { DashboardComponent } from './presentation/dashboard/dashboard.component';
import { ContractCreateComponent } from './presentation/contract-create/contract-create.component';
import { ContractDetailComponent } from './presentation/contract-detail/contract-detail.component';
import { authGuard } from './core/auth-guard';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [authGuard] },
  { path: 'contracts/create', component: ContractCreateComponent, canActivate: [authGuard] },
  { path: 'contracts/:id', component: ContractDetailComponent, canActivate: [authGuard] },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];