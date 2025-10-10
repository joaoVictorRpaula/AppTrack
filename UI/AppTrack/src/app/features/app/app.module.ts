import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../shared/shared.module';
import { AppRoutingModule } from './app-routing.module';
import { AppPage } from './app.page';
import { provideHttpClient } from '@angular/common/http';
import { AppListComponent } from './component/app-list/app-list/app-list.component';
import { AppFormComponent } from './component/app-form/app-form.component';

@NgModule({
  imports: [
    CommonModule,
    AppRoutingModule,
    SharedModule
  ],
  declarations: [
    AppPage,
    AppListComponent,
    AppFormComponent
  ],
  providers: [provideHttpClient()]
})
export class AppModule { }
