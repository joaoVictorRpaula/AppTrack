import { BaseEntity } from "../base-entity";
import { CostCenter } from "../cost-center/cost-center";
import { Database } from "../database/database";
import { SupportEmail } from "../support-email/support-email";

export interface App extends BaseEntity {
  Id: number;
  Name: string;
  Code: string;
  Status: number;
  InstallationLocation: string;
  IdCostCenter: number;
  IdDatabase: number;
  CreatedAt: Date;
  ModifiedAt?: Date | null;
  DeletedAt?: Date | null;
  SupportEmail?: SupportEmail[] | null;
  CostCenter?: CostCenter | null;
  Database?: Database | null;
}