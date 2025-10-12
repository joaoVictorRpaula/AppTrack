import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path:'',
        loadChildren: () => import('./features/home/home.module').then(x => x.HomeModule)
    }
];
