import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { DialogMessageService } from '../../../../shared/dialog-message/dialog-message.service';
import { Database } from '../../../../domain/database/database';
import { DatabaseEndpoint } from '../../../../domain/database/database-endpoint';

@Component({
  selector: 'database-list',
  templateUrl: './database-list.component.html',
  styleUrls: ['./database-list.component.scss'],
  standalone: false
})
export class DatabaseListComponent implements OnInit {

  Databases : Database[] = [];
  displayedColumns: string[] = ['DatabaseName', 'ModifiedAt', 'Actions'];
  dataSource : MatTableDataSource<Database> = new MatTableDataSource;

  constructor(
    private readonly DatabaseEndpoint : DatabaseEndpoint,
    private dialog : MatDialog,
    private dialogMessageService : DialogMessageService,
    private router : Router
  ) {
   }

  ngOnInit() {
    this.DatabaseEndpoint.get().subscribe(x => {
      this.Databases = x.value;
      this.dataSource = new MatTableDataSource(this.Databases)
    })
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;

    this.dataSource.data = this.Databases;
    this.dataSource.data = this.dataSource.data.filter(
      (entry) => entry.DatabaseName.toLowerCase().includes(filterValue.toLowerCase()));
  }

  edit(Database : Database)
  {
    this.router.navigate(['database/form'], { queryParams: { id: Database.Id } });
  }

  remove(Databases : Database)
  {
    this.dialogMessageService.openConfirmDialog().afterClosed().subscribe(x => {
      if (x)
        {
          this.DatabaseEndpoint.delete(Databases)
          .pipe(catchError((error : any) => {
            this.dialogMessageService.openErrorDialog(error.error.message);
            return throwError(() => error.error.message);
          }))
          .subscribe(x => {
            this.dialogMessageService.openSuccessDialog().afterClosed().subscribe(x => window.location.reload());
          })
        }
    });
  }

}
