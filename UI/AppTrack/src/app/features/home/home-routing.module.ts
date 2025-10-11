import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Routes } from '@angular/router';
import { HomePage } from './home.page';

const routes: Routes = [
  {
    path:'',
    component: HomePage,
    children: [
      {
        path:"app",
        loadChildren:() => import('../app/app.module').then(x => x.AppModule)
      },
      {
        path:"costcenter",
        loadChildren:() => import('../costcenter/costcenter.module').then(x => x.CostCenterModule)
      },
      {
        path:"database",
        loadChildren:() => import('../database/database.module').then(x => x.DatabaseModule)
      },
    ]
  }
]



@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class HomeRoutingModule { }
