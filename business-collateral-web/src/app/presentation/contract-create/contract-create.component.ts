import { Component, inject, signal, computed, OnInit } from '@angular/core';
import { FormBuilder, FormArray, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import ThaiBahtText from 'thai-baht-text';
import { MasterService } from '../../domain/master.service';
import { UserService, UserItem } from '../../domain/user.service';
import { Branch } from '../../models/master.model';
import { DecimalPipe } from '@angular/common';
import { ContractService } from '../../domain/contract.service';

@Component({
  selector: 'app-contract-create',
  imports: [DecimalPipe, ReactiveFormsModule],
  templateUrl: './contract-create.component.html',
  styleUrl: './contract-create.component.scss',
})
export class ContractCreateComponent implements OnInit {
  private fb = inject(FormBuilder);
  private masterService = inject(MasterService);
  private userService = inject(UserService);
  private router = inject(Router);
  private contractService = inject(ContractService);

  branches = signal<Branch[]>([]);
  users = signal<UserItem[]>([]);
  prefixes = signal<Branch[]>([]);
  personTypes = signal<Branch[]>([]);
  depositAccountTypes = signal<Branch[]>([]);

  // popup ผู้ค้ำ
  showGuarantorPopup = signal<boolean>(false);
  editingIndex = signal<number | null>(null);

  // หลักประกัน
  collateralType = signal<string>('');          // 'deposit' | 'machine'
  showDepositPopup = signal<boolean>(false);
  showMachinePopup = signal<boolean>(false);
  editingCollateralIndex = signal<number | null>(null);

  form = this.fb.group({
    branchId: [null as number | null, Validators.required],
    location: ['', Validators.required],
    contractDate: ['', Validators.required],

    loan: this.fb.group({
      creditorName: ['', Validators.required],
      accountNo: ['', Validators.required],
      openDate: ['', Validators.required],
      creditLimit: [null as number | null, Validators.required],
      interestRate: [null as number | null, [Validators.required, Validators.min(0), Validators.max(100)]],
    }),

    signatory: this.fb.group({
      receiverUserId: [null as number | null, Validators.required],
      witness1UserId: [null as number | null, Validators.required],
    }),

    debtor: this.fb.group({
      personTypeId: [null as number | null, Validators.required],
      prefixId: [null as number | null, Validators.required],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      idCardNo: ['', Validators.required],
      groupCode: ['', Validators.required],
      cif: ['', Validators.required],
      addressNo: [''], moo: [''], building: [''], roomNo: [''], floor: [''],
      village: [''], alley: [''], road: [''], province: [''], district: [''],
      subDistrict: [''], postalCode: [''], phone: [''], nationality: [''],
    }),

    guarantors: this.fb.array([]),
    deposits: this.fb.array([]),
    machines: this.fb.array([]),
  });

  guarantorForm: FormGroup = this.createGuarantorForm();
  depositForm: FormGroup = this.createDepositForm();
  machineForm: FormGroup = this.createMachineForm();

  // ===== ตัวหนังสือวงเงิน =====
  private creditLimit = toSignal(this.form.get('loan.creditLimit')!.valueChanges);
  creditLimitText = computed(() => {
    const v = this.creditLimit();
    return v && v > 0 ? ThaiBahtText(v) : '';
  });

  // ===== ยอดรวมหลักประกัน =====
  private depositsChange = toSignal(this.deposits.valueChanges);
  private machinesChange = toSignal(this.machines.valueChanges);
  totalCollateral = computed(() => {
    this.depositsChange(); this.machinesChange();  // trigger
    const sumDep = this.deposits.controls.reduce((s, c) => s + (Number(c.value.collateralAmount) || 0), 0);
    const sumMac = this.machines.controls.reduce((s, c) => s + (Number(c.value.collateralAmount) || 0), 0);
    return sumDep + sumMac;
  });
  totalCollateralText = computed(() => {
    const v = this.totalCollateral();
    return v > 0 ? ThaiBahtText(v) : '';
  });

  ngOnInit() {
    this.masterService.getBranches().subscribe({ next: (d) => this.branches.set(d) });
    this.userService.getAll().subscribe({ next: (d) => this.users.set(d) });
    this.masterService.getPrefixes().subscribe({ next: (d) => this.prefixes.set(d) });
    this.masterService.getPersonTypes().subscribe({ next: (d) => this.personTypes.set(d) });
    this.masterService.getDepositAccountTypes().subscribe({ next: (d) => this.depositAccountTypes.set(d) });

    // เลือกสาขา → เติมสถานที่จัดทำอัตโนมัติ
    this.form.get('branchId')!.valueChanges.subscribe((id) => {
      const branch = this.branches().find((b) => b.id === id);
      if (branch) {
        this.form.get('location')!.setValue(branch.name);
      }
    });
  }

  // ===== form factories =====
  private createGuarantorForm(): FormGroup {
    return this.fb.group({
      personTypeId: [null as number | null, Validators.required],
      prefixId: [null as number | null, Validators.required],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      idCardNo: ['', Validators.required],
      cif: ['', Validators.required],
      addressNo: [''], moo: [''], building: [''], roomNo: [''], floor: [''],
      village: [''], alley: [''], road: [''], province: [''], district: [''],
      subDistrict: [''], postalCode: [''], phone: [''], nationality: [''],
    });
  }

  private createDepositForm(): FormGroup {
    return this.fb.group({
      depositAccountTypeId: [null as number | null, Validators.required],
      accountNo: ['', Validators.required],
      accountName: ['', Validators.required],
      branchOwner: ['', Validators.required],
      collateralValue: [null as number | null, Validators.required],
      collateralAmount: [null as number | null, Validators.required],
    });
  }

  private createMachineForm(): FormGroup {
    return this.fb.group({
      isRegistered: [true],
      machineList: [''], machineType: [''], machineName: [''],
      brand: [''], model: [''], year: [null as number | null],
      serialNo: [''], quantity: [null as number | null],
      collateralValue: [null as number | null, Validators.required],
      collateralAmount: [null as number | null, Validators.required],
      locationNo: [''],
      refDocType: [''],
      machineKind: [''],
      floor: [''], village: [''], alley: [''], road: [''],
      province: [''], district: [''], subDistrict: [''], postalCode: [''],
      building: [''], roomNo: [''], moo: [''],
      productionCountry: [''], purchaseYear: [null as number | null],
      assetGroup: [''], startDate: [''], purchasePrice: [null as number | null],
      usageStatus: [''], remark: [''],
      // เฉพาะมีทะเบียน
      regNo: [''], issuingAgency: [''], regType: [''], docNo: [''], regDate: [''],
    });
  }

  // ===== ผู้ค้ำ =====
  get guarantors(): FormArray { return this.form.get('guarantors') as FormArray; }
  openAddGuarantor() { this.guarantorForm = this.createGuarantorForm(); this.editingIndex.set(null); this.showGuarantorPopup.set(true); }
  openEditGuarantor(i: number) { this.guarantorForm = this.createGuarantorForm(); this.guarantorForm.patchValue(this.guarantors.at(i).value); this.editingIndex.set(i); this.showGuarantorPopup.set(true); }
  saveGuarantor() {
    if (this.guarantorForm.invalid) { this.guarantorForm.markAllAsTouched(); return; }
    const idx = this.editingIndex();
    if (idx === null) this.guarantors.push(this.fb.group(this.guarantorForm.value));
    else this.guarantors.at(idx).patchValue(this.guarantorForm.value);
    this.showGuarantorPopup.set(false);
  }
  removeGuarantor(i: number) { this.guarantors.removeAt(i); }

  // ===== หลักประกัน: เลือกประเภท =====
  get deposits(): FormArray { return this.form.get('deposits') as FormArray; }
  get machines(): FormArray { return this.form.get('machines') as FormArray; }

  selectCollateralType(type: string) {
    this.collateralType.set(type);
  }

  // ===== popup เงินฝาก =====
  openAddDeposit() { this.depositForm = this.createDepositForm(); this.editingCollateralIndex.set(null); this.showDepositPopup.set(true); }
  openEditDeposit(i: number) { this.depositForm = this.createDepositForm(); this.depositForm.patchValue(this.deposits.at(i).value); this.editingCollateralIndex.set(i); this.showDepositPopup.set(true); }
  saveDeposit() {
    if (this.depositForm.invalid) { this.depositForm.markAllAsTouched(); return; }
    const idx = this.editingCollateralIndex();
    if (idx === null) this.deposits.push(this.fb.group(this.depositForm.value));
    else this.deposits.at(idx).patchValue(this.depositForm.value);
    this.showDepositPopup.set(false);
  }
  removeDeposit(i: number) { this.deposits.removeAt(i); }

  // ===== popup เครื่องจักร =====
  openAddMachine() { this.machineForm = this.createMachineForm(); this.editingCollateralIndex.set(null); this.showMachinePopup.set(true); }
  openEditMachine(i: number) { this.machineForm = this.createMachineForm(); this.machineForm.patchValue(this.machines.at(i).value); this.editingCollateralIndex.set(i); this.showMachinePopup.set(true); }
  saveMachine() {
    if (this.machineForm.invalid) { this.machineForm.markAllAsTouched(); return; }
    const idx = this.editingCollateralIndex();
    if (idx === null) this.machines.push(this.fb.group(this.machineForm.value));
    else this.machines.at(idx).patchValue(this.machineForm.value);
    this.showMachinePopup.set(false);
  }
  removeMachine(i: number) { this.machines.removeAt(i); }

  // ===== helpers =====
  personTypeName(id: number | null): string {
    const t = this.personTypes().find((p) => p.id === id);
    return t ? t.name : '-';
  }

  depositAccountTypeName(id: number | null): string {
    const t = this.depositAccountTypes().find((x) => x.id === id);
    return t ? t.name : '-';
  }

  // แปลงตัวเลขเป็นข้อความบาทไทย (ใช้ในช่องตัวอักษร readonly)
  toThaiText(v: number | null | undefined): string {
    return v && v > 0 ? ThaiBahtText(v) : '';
  }

  // รายการปี พ.ศ. (ย้อนหลัง 70 ปี จนถึงปีปัจจุบัน)
  buddhistYears: number[] = (() => {
    const currentBE = new Date().getFullYear() + 543;
    const years: number[] = [];
    for (let y = currentBE; y >= currentBE - 70; y--) {
      years.push(y);
    }
    return years;
  })();

  get debtorForm() {
    return this.form.get('debtor')!;
  }

  goBack() { this.router.navigate(['/dashboard']); }

  onSubmit() {
    // 1. validate ฟอร์มหลัก
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      alert('กรุณากรอกข้อมูลให้ครบถ้วน');
      return;
    }

    // 2. ต้องมีผู้ค้ำอย่างน้อย 1 คน
    if (this.guarantors.length === 0) {
      alert('กรุณาเพิ่มผู้ให้หลักประกันอย่างน้อย 1 คน');
      return;
    }

    // 3. ต้องเลือกประเภทหลักประกัน + มีรายการ
    const type = this.collateralType();
    if (!type) { alert('กรุณาเลือกประเภทหลักประกัน'); return; }
    if (type === 'deposit' && this.deposits.length === 0) { alert('กรุณาเพิ่มบัญชีเงินฝากอย่างน้อย 1 รายการ'); return; }
    if (type === 'machine' && this.machines.length === 0) { alert('กรุณาเพิ่มเครื่องจักรอย่างน้อย 1 รายการ'); return; }

    const v = this.form.value;

    // ล้างค่าวันที่ว่าง ("") ให้เป็น null ก่อนส่ง (DateOnly รับ "" ไม่ได้)
    const cleanMachines = this.machines.value.map((m: any) => ({
      ...m,
      regDate: m.regDate || null,
      startDate: m.startDate || null,
    }));

    // 4. ประกอบ request ให้ตรง DTO
    const payload = {
      branchId: v.branchId,
      location: v.location,
      contractDate: v.contractDate,
      debtor: v.debtor,
      loan: v.loan,
      guarantors: this.guarantors.value,
      signatory: v.signatory,
      collateral: {
        type: type,
        deposits: type === 'deposit' ? this.deposits.value : [],
        machines: type === 'machine' ? cleanMachines : [],
      },
    };

    // 5. ส่ง POST
    this.contractService.create(payload).subscribe({
      next: (res) => {
        alert('บันทึกสัญญาสำเร็จ');
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        const msg = err?.error?.message || err?.error || 'เกิดข้อผิดพลาดในการบันทึก';
        alert('บันทึกไม่สำเร็จ: ' + msg);
        console.error('create error:', err);
      },
    });
  }
}