import { App } from "../../app";

export interface CostCenter {
  id: number;
  costCenterCode: string;
  createdAt: Date;
  modifiedAt?: Date | null;
  deletedAt?: Date | null;
  app: App[];
}