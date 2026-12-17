/// <reference types="cypress" />
import significantChangeTaskList from '../../pages/significantChangeTaskList';
import { Logger } from '../../support/logger';

describe('Significant change task list', () => {
    beforeEach(() => {
        cy.login();
        Logger.log('Visit the homepage before each test');
        cy.visit('/');
        cy.acceptCookies();
    });

    it('Should navigate to task list from significant change list and display mapped header details', () => {
        cy.visit('/significant-change/project-list');

        cy.getByDataCy('select-projectlist-filter-count')
            .invoke('text')
            .then((countText) => {
                const match = countText.match(/\d+/);
                const count = match ? parseInt(match[0], 10) : 0;

                if (count > 0) {
                    cy.getById('school-name-0').click();

                    // The app appends a query string (e.g. ?returnToFormAMatMenu=False),
                    // so the id must not be anchored to the end of the URL.
                    cy.url().should('match', /\/significant-change\/task-list\/\d+(\?.*)?$/);
                    significantChangeTaskList.verifyHeaderAndSubNavigation();
                    significantChangeTaskList.verifyTaskListContentLayout();
                    cy.get('h3.app-task-list__section').then(($sections) => {
                        const sectionTitles = [...$sections].map((section) => section.textContent?.trim());
                        expect(sectionTitles).to.deep.equal([
                            'Key project dates',
                            'Admissions variation',
                            'Consultation details',
                            'Academy performance',
                            'SEN and alternative provision considerations',
                            'Public Sector Equality Duty',
                            'Land transaction application and planning permission',
                            'Financial details',
                            'High Quality Trust Framework',
                            'Clearance and recommendations',
                        ]);
                    });

                    cy.contains('a', 'Decision and implementation dates').should('be.visible');
                    cy.contains('a', 'Public Sector Equality Duty').should('be.visible');
                    cy.contains('a', 'Local authority objections').should('be.visible');
                    cy.contains('a', 'Religious bodies').should('be.visible');
                } else {
                    cy.contains('There are no matching results.').should('be.visible');
                }
            });
    });
});
