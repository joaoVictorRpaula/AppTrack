import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { CostcenterPage } from './costcenter-page';
import { CostCenterListComponent } from './component/costcenter-list/costcenter-list.component';
import { CostCenterFormComponent } from './component/costcenter-form/costcenter-form.component';

const routes: Routes = [
  {
    path:'',
    component: CostcenterPage,
    children: [
      {
        path: '',
        component: CostCenterListComponent
      },
      {
        path: 'form',
        component: CostCenterFormComponent
      },
      {
        path: 'form/:id',
        component: CostCenterFormComponent
      }
    ]
  }
]



@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CostCenterRoutingModule { }
