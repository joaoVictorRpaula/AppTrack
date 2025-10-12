import { App } from "../../app";
import { BaseEntity } from "../base-entity";

export interface SupportEmail extends BaseEntity {
  Id: number;
  Email: string;
  IdApp: number;
  CreatedAt: Date;
  ModifiedAt?: Date | null;
  DeletedAt?: Date | null;
  App?: App | null;
}