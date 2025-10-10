import { App } from "../../app";

export interface Database {
  id: number;
  databaseName: string;
  createdAt: Date;
  modifiedAt?: Date | null;
  deletedAt?: Date | null;
  app: App[];
}