import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { App } from '../../../../../domain/app/app';
import { AppEndpoint } from '../../../../../domain/app/app-endpoint';
import { DialogMessageService } from '../../../../../shared/dialog-message/dialog-message.service';
import { SharedModule } from '../../../../../shared/shared.module';

@Component({
  selector: 'app-list',
  templateUrl: './app-list.component.html',
  styleUrls: ['./app-list.component.scss'],
  standalone: false
})
export class AppListComponent implements OnInit {

  apps : App[] = [];
  displayedColumns: string[] = ['Name', 'Application Code', 'Cost Center','Database','Status', 'Installation Local'];
  dataSource : MatTableDataSource<App> = new MatTableDataSource;

  constructor(
    private readonly appEndpoint : AppEndpoint,
    private dialog : MatDialog,
    private dialogMessageService : DialogMessageService,
    private router : Router
  ) {
   }

  ngOnInit() {
    this.appEndpoint.get().subscribe(x => {
      this.apps = x.value;
      console.log("Aqui", this.apps)
      this.dataSource = new MatTableDataSource(this.apps)
    })
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;

    this.dataSource.data = this.apps;
    this.dataSource.data = this.dataSource.data.filter(
      (entry) => entry.name.toLowerCase().includes(filterValue.toLowerCase()));
  }

  // edit(app : App)
  // {
  //   this.router.navigate(['app/form'], { queryParams: { id: app.id } });
  // }

  // remove(apps : App)
  // {
  //   this.dialogMessageService.openConfirmDialog().afterClosed().subscribe(x => {
  //     if (x)
  //       {
  //         this.appEndpoint.delete(apps)
  //         .pipe(catchError((error : any) => {
  //           this.dialogMessageService.openErrorDialog(error.error.message);
  //           return throwError(() => error.error.message);
  //         }))
  //         .subscribe(x => {
  //           this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => window.location.reload());
  //         })
  //       }
  //   });
  // }

}
