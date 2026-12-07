import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FilterPlants } from './filter-plants';

describe('FilterPlants', () => {
  let component: FilterPlants;
  let fixture: ComponentFixture<FilterPlants>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FilterPlants]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FilterPlants);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
