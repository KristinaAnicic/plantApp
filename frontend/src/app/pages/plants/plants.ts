import { Component, computed, effect, inject, OnInit, signal, ViewEncapsulation } from '@angular/core';
import { PlantDto } from '../../models/plant.interface';
import { PlantService } from '../../services/plant.service';
import { SearchComponent } from "../../components/search-component/search-component";
import { PlantFilterDto } from '../../models/filter.interface';
import { catchError, debounceTime, distinctUntilChanged, Observable, of, Subject, switchMap } from 'rxjs';
import { ActivatedRoute, Router, RouterLink } from "@angular/router";
import { Pagination } from "../../components/pagination/pagination";
import { AuthService } from '../../services/auth.service';
import { TranslateModule } from '@ngx-translate/core';
import { IdentifyPlantModal } from "../../components/identify-plant-modal/identify-plant-modal";
import { NotificationService } from '../../services/notification.service';
import { ManyPlantAttributesDto } from '../../models/category.interface';
import { toObservable } from '@angular/core/rxjs-interop';
import { FilterPlants } from "../../components/filter-plants/filter-plants";
import { NgClass } from "@angular/common";

@Component({
  selector: 'app-plants',
  imports: [SearchComponent, RouterLink, Pagination, TranslateModule, IdentifyPlantModal, FilterPlants, NgClass],
  encapsulation: ViewEncapsulation.None,
  templateUrl: './plants.html',
  styleUrl: './plants.css',
})
export class Plants implements OnInit {
  private service = inject(PlantService);
  public authService = inject(AuthService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private notificationService = inject(NotificationService);
  
  plants = signal<PlantDto[]>([]);
  total = signal(0);
  currentPage = signal(1);
  isLoading = signal(true);
  isFilterOpen = signal(false);
  filter = signal<PlantFilterDto>({});
  showLowMaintenanceOnly = signal(false);
  multiReference = signal<ManyPlantAttributesDto | null>(null);
  isInitialized = signal(false);
  //selectedSoilFilter = signal<number[]>([]);

  private searchSubject = new Subject<string>();
  currentSearchTerm = signal<string>('');

  isIdentifyPlantModalOpen = signal(false);

  constructor(){
    toObservable(this.filter).pipe(
      switchMap(filter => this.service.getAllPlantsFiltered(filter))
    ).subscribe(response => {
        this.plants.set(response.items);
        this.total.set(response.total);
    });
  }

  ngOnInit(): void {
    this.route.queryParams.pipe(
      switchMap(params => {
        const page = +params['page'] || 1;
        const searchTerm = params['search'] || '';
        
        this.currentSearchTerm.set(searchTerm);
        this.filter.update(current => ({
            ...current,
            name: searchTerm
        }));
        this.currentPage.set(page);

        return this.loadData(searchTerm, page);
      })
    ).subscribe({
      next: (response) => {
        this.plants.set(response.items);
        this.total.set(response.total);
        this.isLoading.set(false);
      },
      error: (err) => {
        console.error("Error while fetching searched plants: ", err);
        this.notificationService.showError(err.error.error);
      }
    })

    this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged()
    ).subscribe(searchTerm => {
        this.router.navigate([], {
        relativeTo: this.route,
        queryParams: { search: searchTerm, page: 1 },
        queryParamsHandling: 'merge'
      });
    })

    this.service.getMultiReferenceCategroies()
      .subscribe((response) => this.multiReference.set(response));
  }

  ngAfterViewInit() {
    requestAnimationFrame(() => {
      this.isInitialized.set(true);
    });
  }

  search(searchString: string) {
    this.searchSubject.next(searchString);
  }

  totalPages = computed(() =>{
    return Math.ceil(this.total()/25)
  })
  
  loadData(searchString: string, page?: number): Observable<any>{
    this.filter().name = searchString;

    /*const request$ = searchString.trim() === '' 
      ? this.service.getAllPlants(page) 
      : this.service.getAllPlantsFiltered(this.filter(), page);*/

    return this.service.getAllPlantsFiltered(this.filter(), page).pipe(
      catchError(err => {
        console.log("Error:", err)
        return of({ items: [], total: 0});
      })
    )
  }

  nextPage(newPage: number){
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { page: newPage },
      queryParamsHandling: 'merge'
    })
  }

  addNewPlantClick(){
    this.router.navigate(['/plant-form']/*, { skipLocationChange: true }*/);
  }

  toggleIdentifyPlantModal(){
    this.isIdentifyPlantModalOpen.update(val => !val);

    if (this.isIdentifyPlantModalOpen()) {
      document.body.classList.add('overflow-hidden');
    } else {
      document.body.classList.remove('overflow-hidden');
    }
  }

  toggleFilter(){
    this.isFilterOpen.update(val => !val);

    if (this.isFilterOpen()) {
      document.body.classList.add('overflow-hidden');
    } else {
      document.body.classList.remove('overflow-hidden');
    }
  }

  ngOnDestroy(): void {
    document.body.classList.remove('overflow-hidden');
    this.searchSubject.complete();
  }
}

