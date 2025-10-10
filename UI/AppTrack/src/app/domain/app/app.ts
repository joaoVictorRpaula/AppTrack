import { CostCenter } from "../cost-center/cost-center";
import { Database } from "../database/database";
import { SupportEmail } from "../support-email/support-email";

export interface App {
  id: number;
  name: string;
  code: string;
  status: number;
  installationLocation: string;
  idCostCenter: number;
  idDatabase: number;
  createdAt: Date;
  modifiedAt?: Date | null;
  deletedAt?: Date | null;
  supportEmail?: SupportEmail[] | null;
  costCenter?: CostCenter | null;
  database?: Database | null;
}