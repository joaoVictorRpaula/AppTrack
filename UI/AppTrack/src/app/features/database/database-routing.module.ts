import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { DatabasePage } from './database.page';
import { DatabaseListComponent } from './component/database-list/database-list.component';
import { DatabaseFormComponent } from './component/database-form/database-form.component';

const routes: Routes = [
  {
    path:'',
    component: DatabasePage,
    children: [
      {
        path: '',
        component: DatabaseListComponent
      },
      {
        path: 'form',
        component: DatabaseFormComponent
      },
      {
        path: 'form/:id',
        component: DatabaseFormComponent
      }
    ]
  }
]



@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DatabaseRoutingModule { }
