export interface ContractList {
  id: number;
  branchName: string;
  debtorName: string;
  cif: string;
  createdByName: string;
  createDate: string;
}

export interface PersonDetail {
  id: number;
  prefixName?: string;
  fullName?: string;
  idCardNo?: string;
  groupCode?: string;
  cif?: string;
  province?: string;
}

export interface LoanDetail {
  creditorName?: string;
  accountNo?: string;
  openDate?: string;
  creditLimit?: number;
  amountText?: string;
  interestRate?: number;
}

export interface SignatoryDetail {
  receiverName?: string;
  witness1Name?: string;
}

export interface DepositDetail {
  accountTypeName?: string;
  accountNo?: string;
  accountName?: string;
  branchOwner?: string;
  collateralValue?: number;
  collateralAmount?: number;
  collateralAmountText?: string;
}

export interface MachineDetail {
  isRegistered: boolean;
  machineName?: string;
  brand?: string;
  model?: string;
  quantity?: number;
  collateralValue?: number;
  collateralAmount?: number;
  collateralAmountText?: string;
  regNo?: string;
}

export interface ContractDetail {
  id: number;
  branchName?: string;
  location?: string;
  contractDate?: string;
  createdByName?: string;
  createDate?: string;
  debtor?: PersonDetail;
  loan?: LoanDetail;
  guarantors: PersonDetail[];
  signatory?: SignatoryDetail;
  collateralType: string;
  deposits: DepositDetail[];
  machines: MachineDetail[];
  totalCollateralAmount: number;
  totalCollateralAmountText: string;
}