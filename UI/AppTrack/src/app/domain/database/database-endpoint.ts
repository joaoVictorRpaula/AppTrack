import { HttpClient } from '@angular/common/http';
import { Injectable } from "@angular/core";
import { BaseEndpoint } from "../base-endpoint";
import { Observable } from 'rxjs';
import { OdataListEntity } from '../odata-list-entity';
import { environment } from '../../../environments/environment';
import { Database } from './database';

@Injectable({
  providedIn:'root'
})
export class DatabaseEndpoint extends BaseEndpoint<Database> {

  get endpointOdata(): string {
    return "/odata/Database";
  }

  get endpoint(): string {
    return "/api/Database";
  }

  constructor(private httpClient : HttpClient) {
    super(httpClient)
  }

  getById(id : Number, queryString? : string): Observable<Database>{
    return this.httpClient.get<Database>(environment.apiUrl + `${this.endpoint}` + `/${id}`)
  }
}
