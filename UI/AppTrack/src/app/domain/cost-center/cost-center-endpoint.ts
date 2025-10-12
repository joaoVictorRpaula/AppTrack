import { HttpClient } from '@angular/common/http';
import { Injectable } from "@angular/core";
import { BaseEndpoint } from "../base-endpoint";
import { Observable } from 'rxjs';
import { OdataListEntity } from '../odata-list-entity';
import { environment } from '../../../environments/environment';
import { CostCenter } from './cost-center';

@Injectable({
  providedIn:'root'
})
export class CostCenterEndpoint extends BaseEndpoint<CostCenter> {

  get endpointOdata(): string {
    return "/odata/CostCenter";
  }

  get endpoint(): string {
    return "/api/CostCenter";
  }

  constructor(private httpClient : HttpClient) {
    super(httpClient)
  }

  getById(id : Number, queryString? : string): Observable<CostCenter>{
    return this.httpClient.get<CostCenter>(environment.apiUrl + `${this.endpoint}` + `/${id}`)
  }
}
