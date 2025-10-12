import { App } from "../../app";
import { BaseEntity } from "../base-entity";

export interface Database extends BaseEntity {
  Id: number;
  DatabaseName: string;
  CreatedAt: Date;
  ModifiedAt?: Date | null;
  DeletedAt?: Date | null;
  App: App[];
}