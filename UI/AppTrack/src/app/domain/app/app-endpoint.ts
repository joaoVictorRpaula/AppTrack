import { HttpClient } from '@angular/common/http';
import { Injectable } from "@angular/core";
import { BaseEndpoint } from "../base-endpoint";
import { Observable } from 'rxjs';
import { OdataListEntity } from '../odata-list-entity';
import { App } from './app';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn:'root'
})
export class AppEndpoint extends BaseEndpoint<App> {

  get endpointOdata(): string {
    return "/odata/App";
  }

  get endpoint(): string {
    return "/api/App";
  }

  constructor(private httpClient : HttpClient) {
    super(httpClient)
  }

  getById(id : Number, queryString? : string): Observable<App>{
    return this.httpClient.get<App>(environment.apiUrl + `${this.endpoint}` + `/${id}`)
  }
}
