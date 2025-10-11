import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../shared/shared.module';
import { provideHttpClient } from '@angular/common/http';
import { CostCenterRoutingModule } from './costcenter-routing.module';
import { CostcenterPage } from './costcenter-page';
import { CostCenterListComponent } from './component/costcenter-list/costcenter-list.component';
import { CostCenterFormComponent } from './component/costcenter-form/costcenter-form.component';

@NgModule({
  imports: [
    CommonModule,
    CostCenterRoutingModule,
    SharedModule
  ],
  declarations: [
    CostcenterPage,
    CostCenterListComponent,
    CostCenterFormComponent
  ],
  providers: [provideHttpClient()]
})
export class CostCenterModule { }
