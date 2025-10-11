import { App } from "../../app";
import { BaseEntity } from "../base-entity";

export interface CostCenter extends BaseEntity {
  Id: number;
  CostCenterCode: string;
  CreatedAt: Date;
  ModifiedAt?: Date | null;
  DeletedAt?: Date | null;
  App: App[];
}