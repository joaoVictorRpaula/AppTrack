import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SharedModule } from '../../shared/shared.module';
import { provideHttpClient } from '@angular/common/http';
import { DatabaseRoutingModule } from './database-routing.module';
import { DatabasePage } from './database.page';
import { DatabaseListComponent } from './component/database-list/database-list.component';
import { DatabaseFormComponent } from './component/database-form/database-form.component';

@NgModule({
  imports: [
    CommonModule,
    DatabaseRoutingModule,
    SharedModule
  ],
  declarations: [
    DatabasePage,
    DatabaseListComponent,
    DatabaseFormComponent
  ],
  providers: [provideHttpClient()]
})
export class DatabaseModule { }
