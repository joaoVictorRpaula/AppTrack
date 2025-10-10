import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { AppPage } from './app.page';
import { AppListComponent } from './component/app-list/app-list/app-list.component';
import { AppFormComponent } from './component/app-form/app-form.component';

const routes: Routes = [
  {
    path:'',
    component: AppPage,
    children: [
      {
        path: '',
        component: AppListComponent
      },
      {
        path: 'form',
        component: AppFormComponent
      },
      {
        path: 'form/:id',
        component: AppFormComponent
      }
    ]
  }
]



@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
