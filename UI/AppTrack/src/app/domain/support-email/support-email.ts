import { App } from "../../app";

export interface SupportEmail {
  id: number;
  email: string;
  idApp: number;
  createdAt: Date;
  modifiedAt?: Date | null;
  deletedAt?: Date | null;
  app?: App | null;
}