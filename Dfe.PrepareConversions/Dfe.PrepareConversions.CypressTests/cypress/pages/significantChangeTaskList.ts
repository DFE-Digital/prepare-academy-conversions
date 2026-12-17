/// <reference types="cypress" />
import BasePage from './basePage';

class SignificantChangeTaskList extends BasePage {
    public path = 'significant-change/task-list';

    public verifyHeaderAndSubNavigation(): this {
        cy.checkPath(this.path);

        cy.getByDataCy('select-heading').should('be.visible');
        cy.get('.govuk-caption-xl').should('contain.text', 'URN:');
        cy.contains('p', 'Trust:').should('be.visible');
        cy.contains('p', 'Type:').should('be.visible');
        cy.contains('p', 'Project owner:').should('be.visible');

        cy.get('strong[id^="project-status-"]')
            .should('be.visible')
            .invoke('attr', 'class')
            .should('match', /govuk-tag--(green|yellow|orange|red|purple)/);

        cy.contains('a.moj-sub-navigation__link', 'Project details')
            .should('be.visible')
            .and('have.attr', 'aria-current', 'page');

        cy.contains('a.moj-sub-navigation__link', 'Record a decision').should('be.visible');

        return this;
    }

    public verifyTaskListContentLayout(): this {
        cy.contains('h2', 'Change tasks')
            .should('be.visible')
            .parent()
            .should('have.class', 'govuk-grid-column-two-thirds')
            .and('not.have.class', 'govuk-grid-column-full');

        cy.get('.app-task-list').should('be.visible');

        return this;
    }

    public verifyConsultationDurationTaskVisible(): this {
        cy.contains('a', 'Consultation').should('be.visible');
        cy.getById('task-status-consultation').should('be.visible');
        return this;
    }

    public verifyConsultationDurationTaskHidden(): this {
        cy.contains('a', 'Consultation').should('not.exist');
        return this;
    }

    public openConsultationDurationTask(): this {
        cy.contains('a', 'Consultation').click();
        return this;
    }

    public openAdmissionsVariationDetailsTask(): this {
        cy.contains('h3.app-task-list__section', 'Admissions variation')
            .next('.app-task-list')
            .contains('a', 'Admissions variation details')
            .click();
        return this;
    }

    public openPlanningPermissionTask(): this {
        cy.contains('h3.app-task-list__section', 'Land transaction application and planning permission')
            .next('.app-task-list')
            .contains('a', 'Planning permission')
            .click();
        return this;
    }

    public verifyFundingTaskVisible(): this {
        cy.contains('a', 'Funding').should('be.visible');
        cy.getById('task-status-funding').should('be.visible');
        return this;
    }

    public verifyFundingTaskHidden(): this {
        cy.contains('a', 'Funding').should('not.exist');
        return this;
    }

    public openFundingTask(): this {
        cy.contains('a', 'Funding').click();
        return this;
    }

    public verifyFhaRisksOrIssuesRaisedTaskVisible(): this {
        cy.contains('a', 'Financial health assessment (FHA) risks or issues raised').should('be.visible');
        cy.getById('task-status-fha-risks-or-issues-raised').should('be.visible');
        return this;
    }

    public openFhaRisksOrIssuesRaisedTask(): this {
        cy.contains('a', 'Financial health assessment (FHA) risks or issues raised').click();
        return this;
    }

    public verifyRecommendationTaskVisible(): this {
        cy.contains('a', 'Significant change recommendation').should('be.visible');
        cy.getById('task-status-significant-change-recommendation').should('be.visible');
        return this;
    }

    public openRecommendationTask(): this {
        cy.contains('a', 'Significant change recommendation').click();
        return this;
    }

    public openOfstedTask(): this {
        cy.contains('h3.app-task-list__section', 'Academy performance')
            .next('.app-task-list')
            .contains('a', 'Ofsted')
            .click();
        return this;
    }

    public verifyOfstedTaskVisible(): this {
        cy.contains('a', 'Ofsted').should('be.visible');
        cy.getById('task-status-ofsted').should('be.visible');
        return this;
    }

    public verifyPublicSectorEqualityDutyTaskVisible(): this {
        cy.contains('a', 'Public Sector Equality Duty').should('be.visible');
        cy.getById('task-status-public-sector-equality-duty').should('be.visible');
        return this;
    }

    public openPublicSectorEqualityDutyTask(): this {
        cy.contains('a', 'Public Sector Equality Duty').click();
        return this;
    }

    public verifyHqtfConsiderationTaskVisible(): this {
        cy.contains('a', 'High Quality Trust Framework (HQTF) consideration').should('be.visible');
        cy.getById('task-status-hqtf-consideration').should('be.visible');
        return this;
    }

    public openHqtfConsiderationTask(): this {
        cy.contains('h3.app-task-list__section', 'High Quality Trust Framework').next('.app-task-list').click();
        return this;
    }

    public verifyAdmissionsVariationRecommendationTaskVisible(): this {
        cy.contains('h3.app-task-list__section', 'Clearance and recommendations')
            .next('.app-task-list')
            .contains('a', 'Admissions variation recommendation')
            .should('be.visible');
        cy.getById('task-status-admissions-variation-recommendation').should('be.visible');
        return this;
    }

    public openAdmissionsVariationRecommendationTask(): this {
        cy.contains('h3.app-task-list__section', 'Clearance and recommendations')
            .next('.app-task-list')
            .contains('a', 'Admissions variation recommendation')
            .click();
        return this;
    }

    public verifyClearanceDetailsTaskVisible(): this {
        cy.contains('h3.app-task-list__section', 'Clearance and recommendations')
            .next('.app-task-list')
            .contains('a', 'Clearance details')
            .should('be.visible');
        cy.getById('task-status-clearance-details').should('be.visible');
        return this;
    }

    public openClearanceDetailsTask(): this {
        cy.contains('h3.app-task-list__section', 'Clearance and recommendations')
            .next('.app-task-list')
            .contains('a', 'Clearance details')
            .click();
        return this;
    }
}

const significantChangeTaskList = new SignificantChangeTaskList();

export default significantChangeTaskList;
